using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.ClientApp.ContractModel;
using Newtonsoft.Json;
using NLog;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class SlideCaptchaClient
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly IHttpClientFactory clients;
        private readonly GiftRiskOptions options;

        public SlideCaptchaClient(IHttpClientFactory clients, GiftRiskOptions options)
        {
            this.clients = clients;
            this.options = options;
        }

        /// <summary>返回服务端明确结果 PASS/FAIL；未取得明确结果时返回 null。</summary>
        public virtual async Task<string> VerifyAsync(VerifySlideTokenCRequest request, string eventID)
        {
            try
            {
                using var client = clients.CreateClient();
                using var message = new HttpRequestMessage(HttpMethod.Post,
                    new Uri(new Uri(options.SlideCaptchaService), "vCode/verifySlideToken"));
                message.Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                using var response = await client.SendAsync(message);
                if (!response.IsSuccessStatusCode)
                {
                    Log.Warn("滑块验真HTTP错误 eventID={0} status={1}", eventID, (int)response.StatusCode);
                    return null;
                }

                var body = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<SlideCaptchaResponse>(body);
                if (result?.Code == 1 && (result.Data?.Code == "0000" || result.Data?.Code == "0001"))
                {
                    var verificationResult = result.Data.Code == "0000" ? "PASS" : "FAIL";
                    Log.Info("滑块验真结束 eventID={0} code={1} verifyResult={2}", eventID, result.Data.Code, verificationResult);
                    return verificationResult;
                }

                Log.Warn("滑块验真结果不可用 eventID={0} m={1} code={2}", eventID, result?.Code, result?.Data?.Code);
                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "滑块验真调用失败 eventID={0}", eventID);
                return null;
            }
        }

        private class SlideCaptchaResponse
        {
            [JsonProperty("m")]
            public int Code { get; set; }
            [JsonProperty("d")]
            public SlideCaptchaData Data { get; set; }
        }

        private class SlideCaptchaData
        {
            [JsonProperty("code")]
            public string Code { get; set; }
            [JsonProperty("sessionId")]
            public string SessionId { get; set; }
        }
    }
}
