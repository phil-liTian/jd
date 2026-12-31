using Mc.PayCenter.Entity;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    [BsonIgnoreExtraElements]
    public class RefundQueryData:WxPayModel
    {
        public RefundQueryData()
        {
            Url = WxPayConfig.RefundQuery;
        }
        /// <summary>
        /// 商家退款单号
        /// </summary>
        [HttpParam("out_refund_no")]
        public string OutRefundNo { get; set; }

        protected override void SetOrderData<T>(T order)
        {
            RefundOrder payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new WxPayException($"应传入{nameof(RefundOrder)}的实例");
            OutRefundNo = payOrder.Id;
        }
    }
}
