using Mc.PayCenter.Entity;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    [BsonIgnoreExtraElements]
    public class WxOrderQueryData:WxPayModel
    {
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }

        public WxOrderQueryData()
        {
            Url = WxPayConfig.OrderQuery;
        }

        protected override void SetOrderData<T>(T order)
        {
            PaymentOrder payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new WxPayException($"应传入{nameof(PaymentOrder)}的实例");
            OutTradeNo = payOrder.Id;
        }
    }
}
