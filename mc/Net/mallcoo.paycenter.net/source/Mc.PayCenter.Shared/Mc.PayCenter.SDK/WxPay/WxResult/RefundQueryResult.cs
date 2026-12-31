using System;
using Mc.PayCenter.SDK.McNotify;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    /// <summary>
    /// 查询微信退款通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RefundQueryResult:WxResult,IRefundNotify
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
        /// 退款笔数
        /// </summary>
        [HttpParam("refund_count")]
        public int RefundCount { get; set; }
        /// <summary>
        /// 商家退款单号列表
        /// </summary>
        [HttpParam("out_refund_no_0")]
        public string OutRefundNos { get; set; }
        /// <summary>
        /// 微信退款单号列表
        /// </summary>
        [HttpParam("refund_id_0")]
        public string WxRefundNos { get; set; }
        /// <summary>
        /// 退款渠道列表
        /// </summary>
        [HttpParam("refund_channel_0")]
        public string RefundChannels { get; set; }
        /// <summary>
        /// 退款资金来源
        /// </summary>
        [HttpParam("refund_account")]
        public string RefundAccount { get; set; }
        /// <summary>
        /// 退款金额列表
        /// </summary>
        [HttpParam("settlement_refund_fee_0")]
        public int RefundFees { get; set; }
        /// <summary>
        /// 代金券使用数量
        /// </summary>
        [HttpParam("coupon_refund_count_0")]
        public int CouponRefundCounts { get; set; }
        /// <summary>
        /// 代金券批次ID
        /// </summary>
        [HttpParam("coupon_refund_batch_id_0_0")]
        public string CouponRefundBatchIds { get; set; }
        /// <summary>
        /// 退款状态列表
        /// </summary>
        [HttpParam("refund_status_0")]
        public string RefundStatuse { get; set; }
        /// <summary>
        /// 退款入账账户列表
        /// </summary>
        [HttpParam("refund_recv_accout_0")]
        public string RefundRecvAccounts { get; set; }
        /// <summary>
        /// 代金券ID列表
        /// </summary>
        [HttpParam("coupon_refund_id_0_0")]
        public string CouponRefundIds { get; set; }
        /// <summary>
        /// 代金券支付金额列表
        /// </summary>
        [HttpParam("coupon_refund_fee_0")]
        public int CouponRefundFees { get; set; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                AppId = AppId,
                Buyer = "",
                RefundNo=WxRefundNos,
                RefundAmount =RefundFees/100.00m,
                TimeEnd = DateTime.Now,
                TransactionId = TransactionId,
            };
        }
    }
}
