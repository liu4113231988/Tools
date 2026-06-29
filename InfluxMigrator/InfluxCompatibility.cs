using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InfluxDB.LineProtocol.Payload
{
    public class LineProtocolPoint
    {
        public string Name { get; }
        public Dictionary<string, string> Tags { get; }
        public Dictionary<string, object> Fields { get; }
        public long? Timestamp { get; }

        public LineProtocolPoint(string name, Dictionary<string, object> fields, Dictionary<string, string>? tags = null, long? timestamp = null)
        {
            Name = name;
            Fields = fields ?? new Dictionary<string, object>();
            Tags = tags ?? new Dictionary<string, string>();
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(EscapeKey(Name));

            // tags
            foreach (var tag in Tags.OrderBy(kv => kv.Key))
            {
                sb.Append(',');
                sb.Append(EscapeKey(tag.Key));
                sb.Append('=');
                sb.Append(EscapeKey(tag.Value));
            }

            sb.Append(' ');

            // fields
            bool first = true;
            foreach (var field in Fields)
            {
                if (!first) sb.Append(',');
                first = false;
                sb.Append(EscapeKey(field.Key));
                sb.Append('=');
                sb.Append(FormatFieldValue(field.Value));
            }

            // timestamp
            if (Timestamp.HasValue)
            {
                sb.Append(' ');
                sb.Append(Timestamp.Value.ToString());
            }

            return sb.ToString();
        }

        private static string EscapeKey(string s)
        {
            return s.Replace("\\", "\\\\").Replace(" ", "\\ ").Replace(",", "\\,").Replace("=", "\\=");
        }

        private static string FormatFieldValue(object value)
        {
            return value switch
            {
                string s => '"' + s.Replace("\"", "\\\"") + '"',
                bool b => b ? "true" : "false",
                int or long or short or byte or uint or ulong or ushort or sbyte => Convert.ToString(value) + "i",
                float or double or decimal => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
                _ => '"' + value.ToString()?.Replace("\"", "\\\"") + '"'
            };
        }
    }
}

namespace InfluxDB.LineProtocol.Client
{
    public class QueryResult
    {
        public bool Success { get; set; }
        public List<InfluxDB.LineProtocol.Payload.LineProtocolPoint> Points { get; set; } = new();
    }

    public class LineProtocolClient : IDisposable
    {
        private readonly Uri _baseUri;
        private readonly string _database;
        private readonly HttpClient _http = new HttpClient();

        public LineProtocolClient(Uri baseUri, string database)
        {
            _baseUri = baseUri;
            _database = database;
        }

        public async Task<QueryResult> QueryAsync(string query)
        {
            var result = new QueryResult();
            var builder = new UriBuilder(_baseUri);
            builder.Path = builder.Path.TrimEnd('/') + "/query";
            var q = $"db={Uri.EscapeDataString(_database)}&q={Uri.EscapeDataString(query)}&epoch=ns";
            builder.Query = q;

            var resp = await _http.GetAsync(builder.Uri);
            if (!resp.IsSuccessStatusCode)
            {
                result.Success = false;
                return result;
            }

            using var stream = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            try
            {
                var root = doc.RootElement;
                var results = root.GetProperty("results");
                if (results.GetArrayLength() == 0)
                {
                    result.Success = true;
                    return result;
                }

                var first = results[0];
                if (!first.TryGetProperty("series", out var seriesElement))
                {
                    result.Success = true;
                    return result;
                }

                foreach (var series in seriesElement.EnumerateArray())
                {
                    var name = series.GetProperty("name").GetString() ?? string.Empty;
                    Dictionary<string, string>? seriesTags = null;
                    if (series.TryGetProperty("tags", out var tagsElement))
                    {
                        seriesTags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var prop in tagsElement.EnumerateObject())
                        {
                            seriesTags[prop.Name] = prop.Value.GetString() ?? string.Empty;
                        }
                    }

                    var columns = series.GetProperty("columns").EnumerateArray().Select(c => c.GetString() ?? string.Empty).ToArray();
                    var values = series.GetProperty("values").EnumerateArray();

                    foreach (var row in values)
                    {
                        var items = row.EnumerateArray().ToArray();
                        var fields = new Dictionary<string, object>();
                        long? timestamp = null;
                        for (int i = 0; i < columns.Length && i < items.Length; i++)
                        {
                            var col = columns[i];
                            var elem = items[i];
                            if (col == "time")
                            {
                                if (elem.ValueKind == JsonValueKind.Number && elem.TryGetInt64(out var t)) timestamp = t;
                                else if (elem.ValueKind == JsonValueKind.String && long.TryParse(elem.GetString(), out var t2)) timestamp = t2;
                                continue;
                            }

                            object? val = elem.ValueKind switch
                            {
                                JsonValueKind.Number => elem.TryGetInt64(out var li) ? (object)li : (object)elem.GetDouble(),
                                JsonValueKind.String => elem.GetString() ?? string.Empty,
                                JsonValueKind.True => (object)true,
                                JsonValueKind.False => (object)false,
                                _ => (object)elem.ToString()
                            };

                            fields[col] = val!;
                        }

                        var point = new InfluxDB.LineProtocol.Payload.LineProtocolPoint(name, fields, seriesTags, timestamp);
                        result.Points.Add(point);
                    }
                }

                result.Success = true;
            }
            catch
            {
                result.Success = false;
            }

            return result;
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }
}

namespace InfluxDB3.Client
{
    public class InfluxDBClient : IDisposable
    {
        private readonly string _host;
        private readonly string _token;
        private readonly string _bucket;
        private readonly string _org;
        private readonly HttpClient _http = new HttpClient();

        public InfluxDBClient(string host, string token, string database, string org = "default")
        {
            _host = host.TrimEnd('/');
            _token = token;
            _bucket = database;
            _org = org;
        }

        public async Task WriteLinesAsync(IEnumerable<string> lines)
        {
            var url = $"{_host}/api/v2/write?bucket={Uri.EscapeDataString(_bucket)}&org={Uri.EscapeDataString(_org)}&precision=ns";
            var content = new StringContent(string.Join('\n', lines), Encoding.UTF8, "text/plain");
            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Add("Authorization", $"Bearer {_token}");
            req.Content = content;

            var resp = await _http.SendAsync(req);
            resp.EnsureSuccessStatusCode();
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }
}
