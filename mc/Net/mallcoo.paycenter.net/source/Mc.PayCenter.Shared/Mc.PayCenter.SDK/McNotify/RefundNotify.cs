using System;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// MC退款通知参数
    /// </summary>
    public class RefundNotify
    {
        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 收款人
        /// </summary>
        public string Buyer { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime TimeEnd { get; set; }
        /// <summary>
        /// 第三方交易号
        /// </summary>
        public string TransactionId { get; set; }
    }
}
