using Mc.PayCenter.Entity;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    /// <summary>
    /// 退款请求数据
    /// </summary>
    public class RefundData:WxPayModel
    {
        public RefundData()
        {
            Url = WxPayConfig.Refund;
        }

        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_refund_no")]
        public string OutRefundNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refund_fee")]
        public int RefundFee { get; set; }
        /// <summary>
        /// 操作员（默认为商户号）
        /// </summary>
        [HttpParam("op_user_id")]
        public string OpUserId { get; set; }
        [HttpParam("refund_account")]
        public string RefundAccount { get; set; }

        protected override void SetOrderData<T>(T order)
        {
            RefundOrder payOrder = order as RefundOrder;
            if(payOrder==null)
                throw new WxPayException($"应传入{nameof(RefundOrder)}的实例");
            OutTradeNo = payOrder.PayOrderId;
            TotalFee = (int)(payOrder.OrderAmount * 100);
            OutRefundNo = payOrder.Id;
            RefundFee = (int)(payOrder.RefundAmount * 100);
            OpUserId = MchId;
        }

        
    }
}
