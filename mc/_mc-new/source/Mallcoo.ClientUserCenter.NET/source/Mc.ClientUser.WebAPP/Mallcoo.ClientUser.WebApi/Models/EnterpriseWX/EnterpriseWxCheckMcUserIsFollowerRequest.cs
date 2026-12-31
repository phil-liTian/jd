using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;

/// <summary>
/// 根据猫酷用户ID和二维码配置ID取企微客户信息请求参数
/// </summary>
public class EnterpriseWxCheckMcUserIsFollowerRequest
{
    /// <summary>
    /// 配置id(用于查询当前猫酷用户有没有关注过后台配置的客户联系人)
    /// </summary>
    [JsonProperty("businessConfigId")]
    public long BusinessConfigId { get; set; }
    
    /// <summary>
    /// 企微用户ID
    /// </summary>
    [JsonProperty("mcUserId")]
    public long UserId { get; set; }
}