using Newtonsoft.Json;

namespace Mc.Gift.ClientApp.ContractModel
{
    /// <summary>
    /// 前端滑块验证凭证，由后端调用已有服务验真。
    /// </summary>
    public class VerifySlideTokenCRequest
    {
        [JsonProperty("appId")]
        public long AppId { get; set; }
        [JsonProperty("sceneId")]
        public long SceneId { get; set; }
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
        [JsonProperty("verifyToken")]
        public string VerifyToken { get; set; }
        [JsonProperty("ip")]
        public string IP { get; set; }
        [JsonProperty("userAgent")]
        public string UserAgent { get; set; }
        [JsonProperty("clientType")]
        public string ClientType { get; set; }
        [JsonProperty("clientVersion", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientVersion { get; set; }
    }
}
