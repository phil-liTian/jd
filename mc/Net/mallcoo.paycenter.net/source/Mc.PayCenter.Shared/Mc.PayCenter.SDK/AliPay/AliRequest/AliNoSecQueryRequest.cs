using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliNoSecQueryRequest: AliNoSecPayData<AliNoSecQueryContent>
    {
        public AliNoSecQueryRequest()
        {
            Method = "alipay.eco.mycar.trade.order.query";
        }
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            BizContent = new AliNoSecQueryContent
            {
                OutBizTradeNo = payOrder.Id,
            };
        }
    }

    public class AliNoSecQueryContent
    {
        [JsonProperty("biz_trade_no")]
        public string BizTradeNo { get; set; }
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
        [JsonProperty("out_biz_trade_no")]
        public string OutBizTradeNo { get; set; }
    }
}
