using System;
using Mc.PayCenter.SDK.McNotify;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付退款查询结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliRefundQueryResult:AliResponse,IRefundNotify
    {
        public AliRefundQueryResult()
        {
            ResponseName = "alipay_trade_fastpay_refund_query_response";
        }

        /// <summary>
        /// 支付宝单号
        /// </summary>
        [HttpParam("trade_no")]
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
        /// <summary>
        /// 商家单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_request_no")]
        [JsonProperty("out_request_no")]
        public string OutRequestNo { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        [HttpParam("refund_reason")]
        [JsonProperty("refund_reason")]
        public string RefundReson { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total_amount")]
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refund_amount")]
        [JsonProperty("refund_amount")]
        public decimal RefundAmount { get; set; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                RefundAmount = RefundAmount,
                RefundNo = TradeNo,
                TimeEnd = DateTime.Now,
                TransactionId = TradeNo,
            };
        }
    }
}
