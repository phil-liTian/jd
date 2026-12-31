using Newtonsoft.Json;
namespace Mc.Mall.ClientApp.Service.Proxy;

/// <summary>
/// 获取滑块验证码会话ID请求
/// </summary>
public class GetSlideSessionIdRequest
{
    /// <summary>
    /// 客户端IP（服务端注入，前端传了会被覆盖）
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
    /// 客户端版本（可选，不传时由服务端置空）
    /// </summary>
    [JsonProperty("clientVersion")]
    public string ClientVersion { get; set; }

    /// <summary>
    /// UUID（ios客户端传openudid, android客户端传androidid, m, pc, wxapp客户端此值为空即可）
    /// </summary>
    [JsonProperty("uuid")]
    public string Uuid { get; set; }

    /// <summary>
    /// 指纹（ios和android客户端从sdk获取, m, pc, wxapp客户端此值为空即可）
    /// </summary>
    [JsonProperty("fingerPrint")]
    public string FingerPrint { get; set; }
}
