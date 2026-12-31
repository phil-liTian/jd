using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;

namespace Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;

/// <summary>
/// 是否关注企微响应结果
/// </summary>
[DataContract]
public class EnterpriseWxCheckResponse : ResponseModel<EnterpriseWxCheckData>
{
    
}

/// <summary>
/// 是否关注企微响应结果
/// </summary>
public class EnterpriseWxCheckData
{
    /// <summary>
    /// 是否关注企微
    /// </summary>
    public bool IsFollowedUserForWecom { get; set; }
}