using InfluxDB.LineProtocol.Client;
using InfluxDB.LineProtocol.Payload;
using InfluxDB3.Client;
using System.Threading;
using System.Collections.Concurrent;
using System.Threading.Channels;
using LineProtocolClient=InfluxDB.LineProtocol.Client.LineProtocolClient;

namespace InfluxMigrator
{
    internal class Program
    {

        // ========== 配置项（根据你的环境修改） ==========
        private const string Influx1ConnectionString = "http://localhost:38086"; // InfluxDB 1.7.9 地址
        private const string Influx1Database = "ofm_tsdb"; // 源数据库
        private const string Influx1Measurement = "INDEX"; // 源测量值

        private const string Influx3ConnectionString = "http://localhost:8181"; // InfluxDB 3.0 地址
        private const string Influx3Token = "apiv3_XaW2Izncqx-D1qY1PZgKdOkxX1hvO7rDTB527X1jpVE7ARfA1O_GV7KZEeqJ9QxyOO9dvT4E5V6mEh8734r__g"; // 3.x 写入 Token（请只保留 token 本身）
        private const string Influx3Org = "default"; // 3.x 所属 Org（根据实际环境修改）
        private const string Influx3Database = "ofm_tsdb"; // 目标数据库 / bucket
        private const int BatchSize = 10000; // 每批次写入条数（可根据性能调整）
        private const int MaxParallelWrites = 4; // 最大并行写入任务数（可根据机器和网络调整）
        // 时间范围与窗口（根据用户提供的时间段调整）
        private static readonly DateTimeOffset SourceStart = DateTimeOffset.Parse("2025-04-10T00:00:00Z");
        private static readonly DateTimeOffset SourceEnd = DateTimeOffset.Parse("2026-02-05T23:59:59Z");
        private static readonly TimeSpan WindowSize = TimeSpan.FromMinutes(10); // 每次查询的时间窗口（30 分钟）

        static async Task Main(string[] args)
        {
            try
            {
                // 1. 初始化客户端
                var influx1Client = new LineProtocolClient(new Uri(Influx1ConnectionString), Influx1Database);
                await MigrateInfluxData(influx1Client);
                Console.WriteLine("数据迁移完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"迁移失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 核心迁移逻辑：分批读取 InfluxDB 1.x 数据 → 转换格式 → 写入 InfluxDB 3.x
        /// </summary>
        /// <param name="influx1Client">InfluxDB 1.x 客户端</param>
        private static async Task MigrateInfluxData(LineProtocolClient influx1Client)
        {
            // 初始化 InfluxDB 3.x 客户端
            using var influx3Client = new InfluxDBClient(
               host: Influx3ConnectionString,
               token: Influx3Token,
               database: Influx3Database);

            // 按时间窗口分批查询，窗口内再按 tag 组合分组并按 BatchSize 写入
            int totalProcessed = 0;
            // 使用 Channel 做生产者-消费者，消费者数量为 MaxParallelWrites
            var channel = Channel.CreateBounded<List<LineProtocolPoint>>(new BoundedChannelOptions(MaxParallelWrites * 8)
            {
                SingleReader = false,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.Wait
            });

            var consumers = new List<Task>();
            for (int i = 0; i < MaxParallelWrites; i++)
            {
                consumers.Add(Task.Run(async () =>
                {
                    await foreach (var batch in channel.Reader.ReadAllAsync())
                    {
                        try
                        {
                            await WriteBatchToInflux3(influx3Client, batch);
                            Interlocked.Add(ref totalProcessed, batch.Count);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"批次写入失败（消费者）：{ex.Message}");
                            throw;
                        }
                    }
                }));
            }

            for (var windowStart = SourceStart; windowStart < SourceEnd; windowStart = windowStart.Add(WindowSize))
            {
                var windowEnd = windowStart.Add(WindowSize);
                if (windowEnd > SourceEnd) windowEnd = SourceEnd;

                string timeQuery = $"SELECT * FROM {Influx1Measurement} WHERE time >= '{windowStart:yyyy-MM-ddTHH:mm:ssZ}' AND time < '{windowEnd:yyyy-MM-ddTHH:mm:ssZ}'";
                var windowResult = await influx1Client.QueryAsync(timeQuery);

                if (!windowResult.Success)
                {
                    Console.WriteLine($"查询时间窗口 {windowStart:yyyy-MM-ddTHH:mm} - {windowEnd:yyyy-MM-ddTHH:mm} 失败，跳过");
                    continue;
                }

                if (windowResult.Points == null || !windowResult.Points.Any())
                {
                    Console.WriteLine($"时间窗口 {windowStart:yyyy-MM-ddTHH:mm} - {windowEnd:yyyy-MM-ddTHH:mm} 无数据");
                    continue;
                }

                // 进一步按 tag 组合分组，避免一次性写入大量不同 tag 的点
                var groups = windowResult.Points
                    .Where(p => p.Name == Influx1Measurement)
                    .GroupBy(p => string.Join('|', p.Tags.OrderBy(kv => kv.Key).Select(kv => kv.Key + "=" + kv.Value)) );

                foreach (var g in groups)
                {
                    var batchPoints = new List<LineProtocolPoint>();
                    foreach (var point in g)
                    {
                        var converted = ConvertToInflux3Point(point);
                        batchPoints.Add(converted);

                        if (batchPoints.Count >= BatchSize)
                        {
                            var copy = new List<LineProtocolPoint>(batchPoints);
                            await channel.Writer.WriteAsync(copy);
                            Console.WriteLine($"已将批次写入队列 (到 {windowEnd:yyyy-MM-ddTHH:mm})");
                            batchPoints.Clear();
                        }
                    }

                    // 写入此分组残余
                    if (batchPoints.Count > 0)
                    {
                        var copy = new List<LineProtocolPoint>(batchPoints);
                        await channel.Writer.WriteAsync(copy);
                        Console.WriteLine($"已将批次写入队列 (到 {windowEnd:yyyy-MM-ddTHH:mm})");
                        batchPoints.Clear();
                    }
                }
            }

            // 完成写入并等待消费者结束
            channel.Writer.Complete();
            if (consumers.Count > 0) await Task.WhenAll(consumers);
            Console.WriteLine($"总共处理 {totalProcessed} 条数据");

        }

        /// <summary>
        /// 将 InfluxDB 1.x 的 LineProtocolPoint 转换为 3.x 兼容格式（处理 Tag/Field 同名等问题）
        /// </summary>
        /// <param name="originalPoint">源数据点</param>
        /// <returns>兼容 3.x 的数据点</returns>
        private static LineProtocolPoint ConvertToInflux3Point(LineProtocolPoint originalPoint)
        {
            // 1. 提取 Tag（去重 + 校验：Tag 名不能与 Field 名重复）
            var tags = new Dictionary<string, string>(originalPoint.Tags, StringComparer.OrdinalIgnoreCase);
            // 提取唯一的 Field（假设只有一个 value 类型的 field）
            var field = originalPoint.Fields.First();

            // 关键：如果 Tag 名与 Field 名重复，自动重命名 Tag（3.x 不允许同名）
            if (tags.ContainsKey(field.Key))
            {
                string newTagName = $"{field.Key}_tag";
                tags[newTagName] = tags[field.Key];
                tags.Remove(field.Key);
                Console.WriteLine($"警告：Tag 与 Field 同名 [{field.Key}]，已将 Tag 重命名为 [{newTagName}]");
            }

            // 2. 构建 3.x 兼容的 Field（确保类型一致）
            var fields = new Dictionary<string, object>
            {
                { field.Key, field.Value } // 保留原 Field 名和值
            };

            // 3. 构建新的 LineProtocolPoint（兼容 3.x）
            return new LineProtocolPoint(
                name: originalPoint.Name,
                fields: fields,
                tags: tags,
                timestamp: originalPoint.Timestamp
            );
        }

        /// <summary>
        /// 批量写入数据到 InfluxDB 3.x
        /// </summary>
        /// <param name="influx3Client">3.x 客户端</param>
        /// <param name="batchPoints">批次数据点</param>
        private static async Task WriteBatchToInflux3(InfluxDBClient influx3Client, List<LineProtocolPoint> batchPoints)
        {
            try
            {
                // 将 LineProtocolPoint 转换为 LineProtocol 字符串
                var lineProtocolLines = batchPoints.Select(p => p.ToString());
                // 批量写入（使用 3.x 官方客户端的 WriteLinesAsync 方法）
                await influx3Client.WriteLinesAsync(lineProtocolLines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批次写入失败：{ex.Message}");
                throw; // 抛出异常终止迁移，也可根据需求改为重试逻辑
            }
        }
    }
}
