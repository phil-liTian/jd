namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelRefundOrder
    {
        public string RefundOrderId { get; set; }
        public string PayOrderId { get; set; }

        public string PayFlowId { get; set; }
        public int RefundAmount { get; set; }
        public int OrderAmount { get; set; }
        public string PayTransactionId { get; set; }
        public string RefundReason { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 退款单创建时间
        /// </summary>
        public string RefundCreateTime { get; set; }
    }
}
