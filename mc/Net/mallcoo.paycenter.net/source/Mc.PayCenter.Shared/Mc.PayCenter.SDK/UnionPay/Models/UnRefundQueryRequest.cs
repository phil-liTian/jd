using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;

namespace Mc.PayCenter.SDK.UnionPay.Models
{
    public class UnRefundQueryRequest:UnPayQueryRequest
    {
        public UnRefundQueryRequest()
        {
            TxnSubType = UnPayConfig.QueryTxnType;
        }

        public override void InitOrder(object order, UnionPayAccount account)
        {
            var rOrder = order as RefundOrder;
            if(rOrder==null)
                throw new Exception("退款单数据异常");
            CertId = Cert.SerialNumber;
            OrderId = rOrder.Id;
            TxnTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
