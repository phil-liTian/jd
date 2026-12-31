using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliNoSecRefundRequest: AliNoSecPayData<AliNoSecRefundContent>
    {
        public AliNoSecRefundRequest()
        {
            Method = "alipay.eco.mycar.parking.order.refund";
        }
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var rOrder = order as RefundOrder;
            if (rOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            BizContent = new AliNoSecRefundContent
            {
                OutRefundNo = rOrder.Id,
                OrderNo = rOrder.TransactionId,
                OutOrderNo = rOrder.PayOrderId,
                RefundFee = rOrder.RefundAmount,
                RefundReason = rOrder.RefundDes,
            };
        }
    }

    public class AliNoSecRefundContent
    {
        [JsonProperty("order_no")]
        public string OrderNo { get; set; }
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }         
        [JsonProperty("out_refund_no")]
        public string OutRefundNo { get; set; }       
        [JsonProperty("refund_fee")]
        public decimal RefundFee { get; set; }
        [JsonProperty("refund_reason")]
        public string RefundReason { get; set; }
    }
}
