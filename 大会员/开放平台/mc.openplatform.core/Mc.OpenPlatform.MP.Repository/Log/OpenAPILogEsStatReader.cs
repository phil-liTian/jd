using Elasticsearch.Net;
using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.Repository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 从单个月索引聚合一个小时的请求次数。不取文档正文。
    /// </summary>
    public class OpenAPILogEsStatReader : OpenPlatformBaseRepository_ES<APILog, string>
    {
        private const int PageSize = 1000;
        private const string AggName = "calls";

        public OpenAPILogEsStatReader(string index) : base(index, "openapilog")
        {
        }

        /// <summary>
        /// 统计北京时间 hourStart 起的一小时。ES 的 Time 按 UTC 比较，查询范围减 8 小时，与后台日志查询一致。
        /// 只计 TraceID 不存在的请求日志。
        /// </summary>
        public async Task<List<OpenAPICallBucket>> AggregateRequestCountAsync(DateTime hourStart)
        {
            string appIdField;
            string apiNameField;
            try
            {
                appIdField = await ResolveAggFieldAsync(nameof(APILog.AppID));
                apiNameField = await ResolveAggFieldAsync(nameof(APILog.APIName));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(DescribeException(Index, ex), ex);
            }
            var esStart = DateTime.SpecifyKind(hourStart.AddHours(-8), DateTimeKind.Unspecified);
            var esEnd = DateTime.SpecifyKind(hourStart.AddHours(1).AddHours(-8), DateTimeKind.Unspecified);
            var result = new List<OpenAPICallBucket>();
            CompositeKey after = null;

            while (true)
            {
                var afterKey = after;
                ISearchResponse<APILog> response;
                try
                {
                    response = await client.SearchAsync<APILog>(s => s
                    .Index(Index)
                    .Size(0)
                    .TrackTotalHits(false)
                    .RequestConfiguration(r => r.RequestTimeout(TimeSpan.FromSeconds(30)))
                    .Query(q => new BoolQuery
                    {
                        Filter = new QueryContainer[]
                        {
                            new DateRangeQuery
                            {
                                Field = nameof(APILog.Time),
                                GreaterThanOrEqualTo = esStart,
                                LessThan = esEnd
                            }
                        },
                        MustNot = new QueryContainer[]
                        {
                            new ExistsQuery { Field = nameof(APILog.TraceID) }
                        }
                    })
                    .Aggregations(a => a.Composite(AggName, c =>
                    {
                        var descriptor = c.Size(PageSize).Sources(src => src
                            .Terms("AppID", t => t.Field(appIdField).MissingBucket())
                            .Terms("APIName", t => t.Field(apiNameField).MissingBucket()));
                        if (afterKey != null)
                        {
                            descriptor = descriptor.After(afterKey);
                        }
                        return descriptor;
                    })));
                }
                catch (Exception ex) when (!(ex is InvalidOperationException))
                {
                    throw new InvalidOperationException(DescribeException(Index, ex), ex);
                }

                if (response == null || !response.IsValid)
                {
                    throw new InvalidOperationException(DescribeResponse(Index, response));
                }

                var agg = response.Aggregations?.Composite(AggName);
                if (agg?.Buckets == null || agg.Buckets.Count == 0)
                {
                    break;
                }

                foreach (var bucket in agg.Buckets)
                {
                    result.Add(new OpenAPICallBucket
                    {
                        AppID = ReadKey(bucket.Key, "AppID"),
                        APIName = ReadKey(bucket.Key, "APIName"),
                        CallCount = bucket.DocCount.GetValueOrDefault()
                    });
                }

                if (agg.Buckets.Count < PageSize || agg.AfterKey == null)
                {
                    break;
                }
                after = agg.AfterKey;
            }

            return result;
        }

        private async Task<string> ResolveAggFieldAsync(string fieldName)
        {
            var mapping = default(GetMappingResponse);
            try
            {
                mapping = await client.Indices.GetMappingAsync(new GetMappingRequest(Index)
                {
                    RequestConfiguration = new RequestConfiguration { RequestTimeout = TimeSpan.FromSeconds(15) }
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(DescribeException(Index, ex), ex);
            }
            if (mapping == null || !mapping.IsValid)
            {
                throw new InvalidOperationException(DescribeResponse(Index, mapping));
            }

            foreach (var index in mapping.Indices)
            {
                var field = PickField(index.Value?.Mappings?.Properties, fieldName);
                if (!string.IsNullOrEmpty(field))
                {
                    return field;
                }
            }
            return fieldName;
        }

        private static string PickField(IProperties properties, string fieldName)
        {
            if (properties == null || !properties.TryGetValue(fieldName, out var property))
            {
                return null;
            }

            var text = property as TextProperty;
            if (text?.Fields != null && text.Fields.ContainsKey("keyword"))
            {
                return fieldName + ".keyword";
            }
            return fieldName;
        }

        private static string ReadKey(CompositeKey key, string name)
        {
            if (key == null)
            {
                return string.Empty;
            }

            foreach (var item in key)
            {
                if (item.Key == name)
                {
                    return item.Value == null ? string.Empty : Convert.ToString(item.Value) ?? string.Empty;
                }
            }
            return string.Empty;
        }

        private static string DescribeResponse(string index, IResponse response)
        {
            if (response == null)
            {
                return index + " ES没有返回结果";
            }

            var serverReason = response.ServerError?.Error?.Reason;
            if (string.IsNullOrWhiteSpace(serverReason) && response.ServerError?.Error?.RootCause != null)
            {
                foreach (var cause in response.ServerError.Error.RootCause)
                {
                    if (!string.IsNullOrWhiteSpace(cause?.Reason))
                    {
                        serverReason = cause.Reason;
                        break;
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(serverReason))
            {
                return index + " " + serverReason;
            }
            if (response.OriginalException != null)
            {
                return DescribeException(index, response.OriginalException);
            }
            var debug = Trim(response.DebugInformation);
            return string.IsNullOrWhiteSpace(debug) ? index + " ES聚合失败" : index + " " + debug;
        }

        private static string DescribeException(string index, Exception ex)
        {
            var text = new StringBuilder(index);
            var current = ex;
            while (current != null)
            {
                if (!string.IsNullOrWhiteSpace(current.Message))
                {
                    text.Append(' ').Append(current.GetType().Name).Append(':').Append(' ').Append(current.Message);
                }
                var elastic = current as ElasticsearchClientException;
                if (!string.IsNullOrWhiteSpace(elastic?.DebugInformation))
                {
                    text.Append(' ').Append(Trim(elastic.DebugInformation));
                    break;
                }
                current = current.InnerException;
            }
            return Trim(text.ToString());
        }

        private static string Trim(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            text = text.Replace("\r", " ").Replace("\n", " ");
            return text.Length <= 800 ? text : text.Substring(0, 800);
        }
    }

    /// <summary>
    /// ES composite 聚合的一格。
    /// </summary>
    public class OpenAPICallBucket
    {
        public string AppID { get; set; } = string.Empty;
        public string APIName { get; set; } = string.Empty;
        public long CallCount { get; set; }
    }
}
