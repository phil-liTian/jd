using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;

/// <summary>
/// 根据猫酷用户ID和商场ID取企微客户信息请求参数
/// </summary>
public class EnterpriseWxCheckByMcUserIsFollowerRequest
{
    /// <summary>
    /// 商场ID
    /// </summary>
    [JsonProperty("mallId")]
    public long MallId { get; set; }
    
    /// <summary>
    /// 企微用户ID
    /// </summary>
    [JsonProperty("mcUserId")]
    public long UserId { get; set; }
}