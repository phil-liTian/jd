using Mc.Settlement.Enum;
using System;

namespace Mc.Coupon.Weixin.Task.MQService.Model
{
    /// <summary>
    /// 业务资金使用明细
    /// </summary>
    public class CouponSettlementDetail
    {
        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ISPNO { get; set; }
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
        public long Amount { get; set; }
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
        public UseType UseType { get; set; }
        /// <summary>
        /// Mallcoo业务资金使用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级ID
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级ID
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefNO { get; set; }
        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefNO { get; set; }
        /// <summary>
        ///操作时间
        /// </summary>
        public DateTime OptionTime { get; set; }
    }
}