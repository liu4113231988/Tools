using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace InfluxdbApp
{
    public partial class InfluxdbDataCheckForm : Form
    {
        private readonly InfluxdbConfig _cfg = new InfluxdbConfig();
        private CancellationTokenSource? _cts;
        private Button btnCancel;
        public InfluxdbDataCheckForm()
        {
            InitializeComponent();

            List<string> unitList = new List<string> { "月", "周", "日" };
            cboTimeUnit.DataSource = unitList;
            _cfg.Host = "http://127.0.0.1:38086";
            _cfg.DbName = "ofm_tsdb";
            _cfg.Measurement = "INDEX";
            _cfg.UserName = "ofm";
            _cfg.Password = "ofm";
            DateTime endTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
            _cfg.BeginTime = endTime.AddDays(-30);
            _cfg.EndTime = endTime;
            _cfg.TimeUnit = "月";
            InfluxdbSource.DataSource = _cfg;

            btnStatistics.Click += BtnStatistics_Click;
            btnCancel.Enabled = false;

        }

        private async void BtnStatistics_Click(object? sender, EventArgs e)
        {
            // 禁用开始，启用取消
            btnStatistics.Enabled = false;
            // 统计进行时禁用导出
            try { btnExport.Enabled = false; } catch { }
            btnCancel.Enabled = true;
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            bool cancelled = false;

            if (string.IsNullOrWhiteSpace(_cfg.FilePath) || !File.Exists(_cfg.FilePath))
            {
                btnStatistics.Enabled = true;
                btnCancel.Enabled = false;
                MessageBox.Show("请先选择包含测点的文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<string> points = File.ReadAllLines(_cfg.FilePath)
                .Select(l => l?.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct()
                .ToList();

            if (points.Count == 0)
            {
                btnStatistics.Enabled = true;
                btnCancel.Enabled = false;
                MessageBox.Show("测点文件中没有有效测点", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime begin = _cfg.BeginTime;
            DateTime end = _cfg.EndTime;
            string unit = _cfg.TimeUnit ?? (cboTimeUnit?.Text ?? "月");

            Func<DateTime, DateTime> nextPeriod;
            Func<DateTime, string> formatLabel;

            if (unit == "月")
            {
                nextPeriod = dt => dt.AddMonths(1);
                formatLabel = dt => dt.ToString("yyyy-MM");
            }
            else if (unit == "周")
            {
                nextPeriod = dt => dt.AddDays(7);
                formatLabel = dt => dt.ToString("yyyy-MM-dd");
            }
            else // 日
            {
                nextPeriod = dt => dt.AddDays(1);
                formatLabel = dt => dt.ToString("yyyy-MM-dd");
            }

            // 生成周期起点列表
            List<DateTime> periodStarts = new List<DateTime>();
            DateTime cur;
            if (unit == "月")
            {
                cur = new DateTime(begin.Year, begin.Month, 1, 0, 0, 0);
            }
            else
            {
                cur = begin;
            }

            while (cur < end)
            {
                periodStarts.Add(cur);
                cur = nextPeriod(cur);
            }

            if (periodStarts.Count == 0)
            {
                MessageBox.Show("请选择有效的起止时间范围", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 如果超过24个周期，只保留最后24个
            if (periodStarts.Count > 24)
            {
                periodStarts = periodStarts.Skip(periodStarts.Count - 24).ToList();
            }

            // 构建 DataGridView
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgv.Columns.Add("point", "测点");
            foreach (var ps in periodStarts)
            {
                dgv.Columns.Add(ps.ToString("o"), formatLabel(ps));
            }
            dgv.Columns.Add("total", "累计");

            panelResult.Controls.Clear();
            panelResult.Controls.Add(dgv);

            // 进度条设置
            pgBar.Minimum = 0;
            pgBar.Maximum = points.Count;
            pgBar.Value = 0;

            using var client = new HttpClient();
            if (!string.IsNullOrEmpty(_cfg.UserName))
            {
                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_cfg.UserName}:{_cfg.Password}"));
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
            }

            // 计算每个周期的实际区间（periodStarts -> periodEnds），对“月”对齐自然月
            var periodEnds = new List<DateTime>();
            for (int i = 0; i < periodStarts.Count; i++)
            {
                DateTime next = (i + 1 < periodStarts.Count) ? periodStarts[i + 1] : end;
                periodEnds.Add(next);
            }

            try
            {
                for (int i = 0; i < points.Count; i++)
                {
                    if (token.IsCancellationRequested)
                    {
                        cancelled = true;
                        break;
                    }

                    string point = points[i];
                    long[] counts = new long[periodStarts.Count];

                    for (int p = 0; p < periodStarts.Count; p++)
                    {
                        if (token.IsCancellationRequested)
                        {
                            cancelled = true;
                            break;
                        }

                        // 对每个周期做单独查询，保证按自然月分割时准确对齐
                        DateTime ps = periodStarts[p];
                        DateTime pe = periodEnds[p];

                        // 限定到用户选择的范围（start可能早于 begin）
                        DateTime qStart = ps < begin ? begin : ps;
                        DateTime qEnd = pe > end ? end : pe;
                        if (qStart >= qEnd)
                        {
                            counts[p] = 0;
                            continue;
                        }

                        string measurement = _cfg.Measurement ?? "";
                        string qStartIso = qStart.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
                        string qEndIso = qEnd.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");

                        string query = $"SELECT COUNT(*) FROM \"{measurement}\" WHERE \"tag\"='{point}' AND time >= '{qStartIso}' AND time < '{qEndIso}'";
                        string url = _cfg.Host?.TrimEnd('/') + $"/query?db={Uri.EscapeDataString(_cfg.DbName ?? "")} &epoch=ms&q={Uri.EscapeDataString(query)}";
                        url = url.Replace(" \u0026epoch", "&epoch");

                        try
                        {
                            var resp = await client.GetAsync(url.Replace(" ", "%20"), token);
                            resp.EnsureSuccessStatusCode();
                            var txt = await resp.Content.ReadAsStringAsync();

                            using var doc = JsonDocument.Parse(txt);
                            var root = doc.RootElement;
                            if (root.TryGetProperty("results", out var results) && results.GetArrayLength() > 0)
                            {
                                var r0 = results[0];
                                if (r0.TryGetProperty("series", out var series) && series.GetArrayLength() > 0)
                                {
                                    var s0 = series[0];
                                    if (s0.TryGetProperty("values", out var values) && values.GetArrayLength() > 0)
                                    {
                                        // Influx 返回形式: [[time,count]] 或 [[null]]，取第一行第二列为 count
                                        var first = values[0];
                                        if (first.GetArrayLength() >= 2 && first[1].ValueKind != JsonValueKind.Null)
                                        {
                                            counts[p] = first[1].GetInt64();
                                        }
                                        else
                                        {
                                            counts[p] = 0;
                                        }
                                    }
                                }
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            cancelled = true;
                            break;
                        }
                        catch
                        {
                            counts[p] = 0;
                        }
                    }

                    if (cancelled) break;

                    long total = counts.Sum();
                    var row = new List<object> { point };
                    row.AddRange(counts.Select(c => (object)c));
                    row.Add(total);
                    dgv.Rows.Add(row.ToArray());

                    pgBar.Value = i + 1;
                    Application.DoEvents();
                }
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }
            finally
            {
                btnStatistics.Enabled = true;
                btnCancel.Enabled = false;
                try { _cts?.Dispose(); } catch { }
                _cts = null;
            }

            if (cancelled)
            {
                MessageBox.Show("统计已取消", "已取消", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 启用设计器上的导出按钮（如果存在）
            try { btnExport.Enabled = true; } catch { }

            MessageBox.Show("统计完成", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            try { _cts?.Cancel(); } catch { }
        }

        private void btnSaveConfig_Click(object? sender, EventArgs e)
        {

        }

        private void btnSelectFile_Click(object? sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "请选择文件",
                Filter = "CSV或TXT 文件|*.csv;*.txt;"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _cfg.FilePath = openFileDialog.FileName;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // 在 panelResult 中查找第一个 DataGridView 并导出其内容为 CSV
            var dgv = panelResult.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dgv == null)
            {
                MessageBox.Show("当前没有可导出的数据表格", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = "export.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            var headers = dgv.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText ?? c.Name).ToList();
            sb.AppendLine(string.Join(",", headers.Select(h => '"' + h.Replace("\"", "\"\"") + '"')));

            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.IsNewRow) continue;
                var cells = r.Cells.Cast<DataGridViewCell>().Select(c => (c.Value?.ToString() ?? "").Replace("\"", "\"\"")).Select(v => '"' + v + '"');
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
        }
    }

    public class InfluxdbConfig : INotifyPropertyChanged
    {
        private string _host;
        public string Host
        {
            get => _host;
            set { _host = value; OnChange(); }
        }

        private string _dbName;
        public string DbName
        {
            get => _dbName;
            set { _dbName = value; OnChange(); }
        }

        private string _measurement;
        public string Measurement
        {
            get => _measurement;
            set { _measurement = value; OnChange(); }
        }


        private string _userName;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnChange(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnChange(); }
        }

        private DateTime _beginTime;

        public DateTime BeginTime
        {
            get => _beginTime;
            set { _beginTime = value; OnChange(); }
        }

        private DateTime _endTime;

        public DateTime EndTime
        {
            get => _endTime;
            set { _endTime = value; OnChange(); }
        }

        private string _filePath;

        public string FilePath
        {
            get => _filePath;
            set { _filePath = value; OnChange(); }
        }

        private string _timeUnit;
        /// <summary>存储下拉选中：年/月/日</summary>
        public string TimeUnit
        {
            get => _timeUnit;
            set { _timeUnit = value; OnChange(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        void OnChange([System.Runtime.CompilerServices.CallerMemberName] string p = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
        }
    }


}
