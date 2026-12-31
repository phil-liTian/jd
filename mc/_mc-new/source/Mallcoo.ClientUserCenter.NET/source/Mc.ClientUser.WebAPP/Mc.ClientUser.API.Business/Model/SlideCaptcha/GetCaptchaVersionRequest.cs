using Newtonsoft.Json;

namespace Mc.ClientUser.API.Business.Model.SlideCaptcha;

/// <summary>
/// 获取验证码版本请求
/// </summary>
public class GetCaptchaVersionRequest
{
    /// <summary>
    /// 场景标识
    /// </summary>
    [JsonProperty("scene")]
    public string Scene { get; set; }
}
