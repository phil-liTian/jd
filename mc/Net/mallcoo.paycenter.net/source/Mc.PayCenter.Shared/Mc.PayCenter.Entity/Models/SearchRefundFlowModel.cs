using Mc.PayCenter.Enum;
using System;

namespace Mc.PayCenter.Entity.Models
{
    /// <summary>
    /// 退款交易流水Model
    /// </summary>
    public class SearchRefundFlowModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public string RefundOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 退款开始时间
        /// </summary>
        public DateTime? StartRefundTime { get; set; }

        /// <summary>
        /// 退款结束时间
        /// </summary>
        public DateTime? EndRefundTime { get; set; }

        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string RefundTradeNo { get; set; }
    }
}
