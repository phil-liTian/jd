using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class RiskCenterClient
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly IHttpClientFactory clients;
        private readonly GiftRiskOptions options;
        public RiskCenterClient(IHttpClientFactory clients, GiftRiskOptions options)
        {
            this.clients = clients;
            this.options = options;
        }

        public virtual async Task QueryAsync(RiskQueryRequest request, GiftRiskRecord record)
        {
            var timer = Stopwatch.StartNew();
            record.QueryTime = DateTime.Now;
            record.HasResponse = false;
            record.ResponseTime = null;
            record.RiskLevel = 1;
            try
            {
                if (string.IsNullOrWhiteSpace(request.Phone))
                {
                    Log.Warn("风控查询缺少会员手机号 eventID={0}", record.ID);
                    return;
                }

                using var client = clients.CreateClient();
                using var message = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(options.ServiceBaseUrl), "api/risk/query"));
                message.Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                var logRequest = JObject.FromObject(request);
                logRequest["phone"] = request.Phone.Length > 7
                    ? request.Phone.Substring(0, 3) + "****" + request.Phone.Substring(request.Phone.Length - 4)
                    : "****";
                logRequest.Remove("blackBox");
                logRequest.Remove("behavior_token");
                Log.Info("风控查询请求 eventID={0} url={1} request={2} blackBoxPresent={3} blackBoxLength={4} behaviorTokenPresent={5} behaviorTokenLength={6}",
                    record.ID, message.RequestUri, logRequest.ToString(Formatting.None),
                    !string.IsNullOrWhiteSpace(request.BlackBox), request.BlackBox?.Length ?? 0,
                    !string.IsNullOrWhiteSpace(request.BehaviorToken), request.BehaviorToken?.Length ?? 0);
                // Keep the same client timeout across headers and body.
                using var timeout = new CancellationTokenSource(client.Timeout);
                using var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
                var responseTime = DateTime.Now;
                using var responseStream = await response.Content.ReadAsStreamAsync();
                using var buffer = new MemoryStream();
                await responseStream.CopyToAsync(buffer, 81920, timeout.Token);
                var body = Encoding.UTF8.GetString(buffer.ToArray());
                Log.Info("风控查询响应 eventID={0} status={1} body={2} elapsedMs={3}", record.ID, (int)response.StatusCode, body, timer.ElapsedMilliseconds);
                if (!response.IsSuccessStatusCode)
                {
                    Log.Warn("风控查询HTTP错误 eventID={0} status={1}", record.ID, (int)response.StatusCode);
                    return;
                }

                var result = JsonConvert.DeserializeObject<RiskQueryResponse>(body);
                record.QueryID = result?.Data?.QueryID;
                if (result?.BizCode == 1 && result.Data != null && result.Data.RiskLevel >= 1 && result.Data.RiskLevel <= 5)
                {
                    record.HasResponse = true;
                    record.ResponseTime = responseTime;
                    record.RiskLevel = result.Data.RiskLevel;
                }
                else
                {
                    Log.Warn("风控查询结果不可用 eventID={0} bizCode={1} bizMsg={2} queryID={3} riskLevel={4}",
                        record.ID, result?.BizCode, result?.BizMsg, result?.Data?.QueryID, result?.Data?.RiskLevel);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控查询失败，使用等级1 eventID={0} hasResponse={1}", record.ID, record.HasResponse);
            }
            finally
            {
                Log.Info("风控查询结束 eventID={0} hasResponse={1} level={2} queryID={3} elapsedMs={4}", record.ID, record.HasResponse, record.RiskLevel, record.QueryID, timer.ElapsedMilliseconds);
            }
        }
    }
}
