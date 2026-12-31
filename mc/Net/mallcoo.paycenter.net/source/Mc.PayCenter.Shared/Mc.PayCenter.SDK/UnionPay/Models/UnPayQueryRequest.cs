using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnPayQueryRequest : UnionPayRequestBase
    {
        [HttpParam("certId")]
        public string CertId { get; set; }
        [HttpParam("orderId")]
        public string OrderId { get; set; }
        [HttpParam("txnTime")]
        public string TxnTime { get; set; }
        [HttpParam("queryId")]
        public string QueryId { get; set; }
        [HttpParam("acqInsCode")]
        public string AcqInsCode { get; set; }
        [HttpParam("channelType")]
        public string ChannelType { get; set; }

        public UnPayQueryRequest()
        {
            TxnType = UnPayConfig.QueryTxnType;
            TxnSubType = UnPayConfig.QueryTxnType;
            BizType = UnPayConfig.QueryBizType;
            ChannelType = UnPayConfig.BackChannalType;
        }

        public override void InitOrder(object order, UnionPayAccount account)
        {
            var qOrder = order as PaymentOrder;
            if(qOrder==null)
                throw new Exception("订单数据异常");
            CertId = Cert.SerialNumber;
            OrderId = qOrder.Id;
            TxnTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
