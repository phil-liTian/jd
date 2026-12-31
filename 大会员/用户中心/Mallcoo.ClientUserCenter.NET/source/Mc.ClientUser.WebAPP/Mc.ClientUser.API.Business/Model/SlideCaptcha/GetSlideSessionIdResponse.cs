using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.Business.Model.SlideCaptcha;

[DataContract]
public class GetSlideSessionIdResponse : ResponseModel<SlideSessionModel>
{
}

public class SlideSessionModel
{
    /// <summary>
    /// AppId
    /// </summary>
    [JsonProperty("appId")]
    public long AppId { get; set; }

    /// <summary>
    /// 场景ID
    /// </summary>

    [JsonProperty("sceneId")]
    public long SceneId { get; set; }

    /// <summary>
    /// 响应码（"0000":通过，"0001":拒绝，"0002":内部错误，"0003":补充验证）
    /// </summary>
    [JsonProperty("code")]
    public string Code { get; set; }

    /// <summary>
    /// 会话ID（0003补充验证时返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }
}
