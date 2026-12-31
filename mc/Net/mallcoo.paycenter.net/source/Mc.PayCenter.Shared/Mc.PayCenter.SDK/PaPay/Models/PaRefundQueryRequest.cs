using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaRefundQueryRequest:PaPayQueryRequest
    {
        public override void InitOrder(object order, PaPayAccount account)
        {
            var pOrder = order as RefundOrder;
            if (pOrder == null)
                throw new Exception("订单数据异常");
            MerchantId = account.MerId;
            MercOrderNo = pOrder.Id;
            OrderTraceNo = pOrder.RefundTransactionId;
        }
    }
}
