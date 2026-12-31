using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>当前登录会员的认证状态查询请求</summary>
    public class PromotionIdentityRequest : RequestModel
    {
        public long MallID { get; set; }
        public string UserToken { get; set; }
    }

    /// <summary>认证服务返回的会员身份事实</summary>
    [DataContract]
    public class PromotionIdentityStatusModel
    {
        [DataMember(Name = "apartmentAuthenticated")]
        public bool ApartmentAuthenticated { get; set; }

        [DataMember(Name = "officeAuthenticated")]
        public bool OfficeAuthenticated { get; set; }
    }
}
