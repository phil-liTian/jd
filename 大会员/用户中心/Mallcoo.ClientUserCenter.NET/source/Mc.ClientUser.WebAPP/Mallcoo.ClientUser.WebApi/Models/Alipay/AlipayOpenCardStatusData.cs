using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayOpenCardStatusData : MemberStateCModel
    {
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }

        /// <summary>
        /// 商户会员卡页面跳转到支付宝卡券详情页面的schema地址
        /// 如：alipays://platformapi/startapp?appId=20000021&b=m&p=111
        /// </summary>
        public string SchemaUrl { get; set; }

        /// <summary>
        /// 支付宝卡实例ID
        /// </summary>
        public string PassID { get; set; }
    }
}