using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝退款查询接口参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliRefundQueryData:AliPayData<RefundQueryContent>
    {
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            Method = "alipay.trade.fastpay.refund.query";
            BizContent = new RefundQueryContent
            {
                OutTradeNo = payOrder.PayOrderId,
                OutRefundNo = payOrder.Id,
            };
        }
    }
    /// <summary>
    /// 支付宝退款查询参数主体
    /// </summary>
    public class RefundQueryContent
    {
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_request_no")]
        [JsonProperty("out_request_no")]
        public string OutRefundNo { get; set; }
    }
}
