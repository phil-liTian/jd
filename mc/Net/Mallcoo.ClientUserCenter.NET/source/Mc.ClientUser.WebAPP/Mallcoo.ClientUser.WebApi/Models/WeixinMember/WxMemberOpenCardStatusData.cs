using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class WxMemberOpenCardStatusData : MemberStateCModel
    {
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
    }
}