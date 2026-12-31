using Newtonsoft.Json;

namespace Mc.ClientUser.API.Business.Model.SlideCaptcha;

/// <summary>
/// 验证滑块验证码token请求
/// </summary>
public class VerifySlideTokenRequest
{
    /// <summary>
    /// 验证token（客户端sdk获取）
    /// </summary>
    [JsonProperty("verifyToken")]
    public string VerifyToken { get; set; }

    /// <summary>
    /// 会话ID（getsessionid返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }

    /// <summary>
    /// 应用ID
    /// </summary>
    [JsonProperty("appId")]
    public long AppId { get; set; }

    /// <summary>
    /// 场景ID
    /// </summary>
    [JsonProperty("sceneId")]
    public long SceneId { get; set; }

    /// <summary>
    /// 客户端IP
    /// </summary>
    [JsonProperty("ip")]
    public string Ip { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    [JsonProperty("userAgent")]
    public string UserAgent { get; set; }

    /// <summary>
    /// 客户端类型（android, ios, pc, wxapp, m）
    /// </summary>
    [JsonProperty("clientType")]
    public string ClientType { get; set; }

    /// <summary>
    /// 客户端版本
    /// </summary>
    [JsonProperty("clientVersion")]
    public string ClientVersion { get; set; }
}
