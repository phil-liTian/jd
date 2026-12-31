using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝退款接口参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliRefundData:AliPayData<RefundContent>
    {
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            Method = "alipay.trade.refund";
            BizContent = new RefundContent
            {
                OutTradeNo = payOrder.PayOrderId,
                RefundAmount = payOrder.RefundAmount,
                RefundDes = payOrder.RefundDes,
                OutRefundNo=payOrder.Id,
                OperatorId = payOrder.OperatorId.ToString()
            };
        }
    }
    /// <summary>
    /// 支付宝退款参数主体
    /// </summary>
    public class RefundContent
    {
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refund_amount")]
        [JsonProperty("refund_amount")]
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        [HttpParam("refund_reason")]
        [JsonProperty("refund_reason")]
        public string RefundDes { get; set; }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_request_no")]
        [JsonProperty("out_request_no")]
        public string OutRefundNo { get; set; }
        /// <summary>
        /// 操作员ID
        /// </summary>
        [HttpParam("operator_id")]
        [JsonProperty("operator_id")]
        public string OperatorId { get; set; }
    }
}
