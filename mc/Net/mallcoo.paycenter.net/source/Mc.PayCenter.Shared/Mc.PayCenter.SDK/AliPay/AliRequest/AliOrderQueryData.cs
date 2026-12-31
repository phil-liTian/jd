using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付订单查询接口参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliOrderQueryData:AliPayData<QueryContent>
    {
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            Method = "alipay.trade.query";
            BizContent = new QueryContent
            {
                OutTradeNo = payOrder.Id,
            };
        }
    }
    /// <summary>
    /// 支付宝订单查询参数主体
    /// </summary>
    public class QueryContent
    {
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty( "out_trade_no")]
        public string OutTradeNo { get; set; }
    }
}
