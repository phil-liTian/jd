using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.UserRiskControl.Model;

[DataContract]
public class UserInterceptResponse : ResponseModel<UserInterceptBizResult>
{
}

public class UserInterceptBizResult
{
    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("bizCode")]
    public int BizCode { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("data")]
    public UserInterceptData Data { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonProperty("msg")]
    public string Message { get; set; }
}

public class UserInterceptData
{
    /// <summary>
    /// 拦截返回code 0 表示不拦截 10 用户冻结 20 黑名单 30 号段(禁止) 31号段(需小程序组件登录)	
    /// </summary>
    [JsonProperty("interceptCode")]
    public int InterceptCode { get; set; }

    /// <summary>
    /// 客服电话	
    /// </summary>
    [JsonProperty("serviceMobile")]
    public string ServiceMobile { get; set; }
}