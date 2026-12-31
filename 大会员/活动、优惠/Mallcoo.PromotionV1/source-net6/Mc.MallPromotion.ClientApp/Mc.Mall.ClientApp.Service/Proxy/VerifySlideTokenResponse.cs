using Newtonsoft.Json;
using System.Runtime.Serialization;
using Mc.Mall.ClientApp.Service.ContractModel;

namespace Mc.Mall.ClientApp.Service.Proxy;
    
[DataContract]
public class VerifySlideTokenResponse : ResponseModel<SlideVerifyModel>
{
}

public class SlideVerifyModel
{
    /// <summary>
    /// 响应码（"0000":验证成功，"0001":验证失败，"0002":内部错误）
    /// </summary>
    [JsonProperty("code")]
    public string Code { get; set; }

    /// <summary>
    /// 会话ID（验证失败后返回）
    /// </summary>
    [JsonProperty("sessionId")]
    public string SessionId { get; set; }
}
