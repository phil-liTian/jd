using System.Runtime.Serialization;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore
{
    public class NewCheckinResponse : CheckInResponse
    {
        [DataMember(Name = "GetCouponResponse")]
        public Mc.ClientUser.API.ContractModel.GetCouponResponse GetCouponResponse { get; set; }
    }
}