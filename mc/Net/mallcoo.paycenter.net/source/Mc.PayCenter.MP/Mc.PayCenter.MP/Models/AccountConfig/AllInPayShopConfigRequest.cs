using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 通知支付商户号配置
    /// </summary>
    public class AllInPayShopConfigRequest
    {

        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 通联支付商户号
        /// </summary>
        public string ChannelMerchantNum { get; set; }

        /// <summary>
        ///账号状态 20 已停用  40 已启用
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 配置类型 0  商户账号 1 商场账号 2平台账号
        /// </summary>
        public int Type { get; set; }
    }
}
