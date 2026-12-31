using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnRefundRequest : UnionPayRequestBase
    {
        [HttpParam("certId")]
        public string CertId { get; set; }
        [HttpParam("channelType")]
        public string ChannelType { get; set; }
        [HttpParam("backUrl")]
        public string BackUrl { get; set; }
        [HttpParam("orderId")]
        public string OrderId { get; set; }
        [HttpParam("txnAmt")]
        public int TxnAmt { get; set; }
        [HttpParam("txnTime")]
        public string TxnTime { get; set; }
        [HttpParam("reqReserved")]
        public string ReqReserved { get; set; }
        [HttpParam("origQryId")]
        public string OrigQryId { get; set; }
        public UnRefundRequest()
        {
            ChannelType = UnPayConfig.ChannelType;
            BackUrl = UnPayConfig.RefundCallBack;
            TxnType = UnPayConfig.RefundTxnType;
            TxnSubType = UnPayConfig.RefundTxnSubType;
        }
        public override void InitOrder(object order, UnionPayAccount account)
        {
            var rOrder = order as RefundOrder;
            if(rOrder==null)
                throw new Exception("订单数据异常");
            base.InitOrder(order, account);
            CertId = Cert.SerialNumber;
            OrderId = rOrder.Id;
            TxnAmt = (int)(rOrder.RefundAmount*100);
            TxnTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            OrigQryId = rOrder.TransactionId;
            MerId = account.MerId;
        }
    }
}
