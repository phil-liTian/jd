using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public sealed class AlipayAppRequest : RequestModel
    {
        public bool IsInvalid() => !IsValid();

        public bool IsValid()
        {
            return MallID > 0 && AppType > -1;
        }

        /// <summary>
        /// 支付宝小程序App业务类型
        /// </summary>
        public int AppType { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}