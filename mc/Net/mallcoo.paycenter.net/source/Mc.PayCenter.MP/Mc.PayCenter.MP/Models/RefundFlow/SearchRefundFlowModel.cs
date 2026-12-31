using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.RefundFlow
{
    /// <summary>
    /// 退款交易流水Model
    /// </summary>
    public class SearchRefundFlowModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public string RefundOrderId { get; set; }

        public string RefundTradeNo { get; set; }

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
    }
}