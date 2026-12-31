using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.UserRiskControl.Model;

/// <summary>
/// 用户黑名单拦截接口
/// </summary>
public class UserInterceptRequest
{
    [JsonProperty("mallId")]
    public long MallID { get; set; }

    [JsonProperty("mobile")]
    public string Mobile { get; set; }

    [JsonProperty("snsType")]
    public int SNSType { get; set; }

    /// <summary>
    /// 是否使用组件
    /// </summary>
    [JsonProperty("useComponent")]
    public bool UseComponent { get; set; }

    /// <summary>
    /// 拦截点  1 注册 2登录
    /// </summary>
    [JsonProperty("interceptPoint")]
    public int InterceptPoint { get; set; }

    [JsonProperty("cardNo")]
    public string CardNo { get; set; }
}