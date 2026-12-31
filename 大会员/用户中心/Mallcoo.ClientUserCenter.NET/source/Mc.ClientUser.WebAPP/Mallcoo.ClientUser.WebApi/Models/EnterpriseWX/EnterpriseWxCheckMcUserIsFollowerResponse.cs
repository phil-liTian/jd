using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;

[DataContract]
public class EnterpriseWxCheckMcUserIsFollowerResponse : ResponseModel<EnterpriseWxCheckMcUserIsFollowerBizResult>
{
     /// <summary>
     /// 是否关注
     /// </summary>
     /// <returns></returns>
     public bool IsFollowed()
     {
          return Data.BizCode == 1 && Data?.Data != null;
     }
}

public class EnterpriseWxCheckMcUserIsFollowerBizResult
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
     public EnterpriseWxCheckMcUserIsFollowerData Data { get; set; }
     
     /// <summary>
     /// 
     /// </summary>
     [JsonProperty("msg")]
     public string Message { get; set; }
}

public class EnterpriseWxCheckMcUserIsFollowerData
{
     /// <summary>
     /// 企微UserID	
     /// </summary>
     [JsonProperty("externalUserId")]
     public string ExternalUserId { get; set; }
     
     /// <summary>
     /// 猫酷UserID	
     /// </summary>
     [JsonProperty("mcUserId")]
     public string UserId { get; set; }
}