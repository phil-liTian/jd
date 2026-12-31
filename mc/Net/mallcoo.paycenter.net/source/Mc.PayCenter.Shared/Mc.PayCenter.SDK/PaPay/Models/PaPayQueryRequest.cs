using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayQueryRequest : PaPayBase
    {
        [HttpParam("transType")]
        public string TransType { get; set; }
        [HttpParam("merchantId")]
        public string MerchantId { get; set; }
        [HttpParam("platMerchantId")]
        public string PlatMerchantId { get; set; }
        [HttpParam("mercOrderNo")]
        public string MercOrderNo { get; set; }
        [HttpParam("orderTraceNo")]
        public string OrderTraceNo { get; set; }

        public PaPayQueryRequest()
        {
            TransType = "005";

        }

        public override void InitOrder(object order, PaPayAccount account)
        {
            var pOrder = order as PaymentOrder;
            if(pOrder==null)
                throw new Exception("订单数据异常");
            MerchantId = account.MerId;
            MercOrderNo = pOrder.Id;
        }
    }
}
