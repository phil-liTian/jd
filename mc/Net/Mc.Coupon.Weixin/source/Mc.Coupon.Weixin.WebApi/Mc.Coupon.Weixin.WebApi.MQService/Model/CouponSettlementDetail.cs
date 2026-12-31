using Mc.Settlement.Enum;

namespace Mc.Coupon.Weixin.WebApi.MQService.Model
{
    /// <summary>
    /// 业务资金使用明细
    /// </summary>
    public class CouponSettlementDetail
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string MallCashNo { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 流水单号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场资金池ID
        /// </summary>
        public long CashPoolingID { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public Settlement.Enum.UseType UseType { get; set; }
        /// <summary>
        /// Mallcoo业务资金使用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
    }
}