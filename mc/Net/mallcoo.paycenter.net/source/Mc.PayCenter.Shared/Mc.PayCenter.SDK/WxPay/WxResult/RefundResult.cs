using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    /// <summary>
    /// 微信退款同步通知结果，所有金额单位为分
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RefundResult:WxResult
    {
        /// <summary>
        /// 微信订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_refund_no")]
        public string OutRefundNo { get; set; }
        /// <summary>
        /// 退款渠道
        /// </summary>
        [HttpParam("refund_channel")]
        public string RefundChannel { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refund_fee")]
        public int RefundFee { get; set; }
        /// <summary>
        /// 退款金额，
        /// 去掉非充值代金券退款金额后的退款金额，退款金额=申请退款金额-非充值代金券退款金额，
        /// 退款金额小于等于申请退款金额
        /// </summary>
        [HttpParam("settlement_refund_fee")]
        public int SettlementRefundFee { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }
        /// <summary>
        /// 货币种类
        /// </summary>
        [HttpParam("fee_type")]
        public string FeeType { get; set; }
        /// <summary>
        /// 现金支付金额
        /// </summary>
        [HttpParam("cash_fee")]
        public int CashFee { get; set; }
        /// <summary>
        /// 现金退款金额
        /// </summary>
        [HttpParam("cash_refund_fee")]
        public int CashRefundFee { get; set; }
        /// <summary>
        /// 代金券或立减优惠退款金额
        /// </summary>
        [HttpParam("coupon_refund_fee_$n")]
        public int CouponRefundFee { get; set; }
        /// <summary>
        /// 代金券使用数量
        /// </summary>
        [HttpParam("coupon_refund_count_$n")]
        public int CouponRefundCount { get; set; }
        /// <summary>
        /// 代金券ID
        /// </summary>
        [HttpParam("coupon_refund_batch_id_$n_$m")]
        public string CouponRefundId { get; set; }
        /// <summary>
        /// 微信退款单号
        /// </summary>
        [HttpParam("refund_id")]
        public string RefundId { get; set; }
    }
}
