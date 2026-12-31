namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelPaymentOrder
    {
        /// <summary>
        /// 订单Id
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string flowId { get; set; }
        /**
         * 金额，注意精度的问题
         */
        public int Amount { get; set; }
        public string OrderDesc { get; set; }
        public ChannelPaymentOrderTime PaymentOrderTime { get; set; }
        public ChannelOrderExtend OrderExtend { get; set; }
    }

    public class ChannelPaymentOrderTime
    {
        public string CreateTime { get; set; }
        public string ExpireTime { get; set; }
        public string PaymentTime { get; set; }
    }
}
