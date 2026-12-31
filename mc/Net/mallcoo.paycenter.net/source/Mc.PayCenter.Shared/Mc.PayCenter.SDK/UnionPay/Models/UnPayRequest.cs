using System;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.UnionPay.PayUtils;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnPayRequest : UnionPayRequestBase
    {
        [HttpParam("certId")]
        public string CertId { get; set; }
        [HttpParam("channelType")]
        public string ChannelType { get; set; }
        #region 商户信息
        [HttpParam("frontUrl")]
        public string FrontUrl { get; set; }
        [HttpParam("backUrl")]
        public string BackUrl { get; set; }
        [HttpParam("frontFailUrl")]
        public string FrontFailUrl { get; set; }
        #endregion
        #region 订单信息
        [HttpParam("orderId")]
        public string OrderId { get; set; }
        [HttpParam("currencyCode")]
        public string CurrencyCode { get; set; }
        [HttpParam("txnAmt")]
        public int TxnAmt { get; set; }
        [HttpParam("txnTime")]
        public string TxnTime { get; set; }
        [HttpParam("payTimeout")]
        public string PayTimeOut { get; set; }
        [HttpParam("reqReserved")]
        public string ReqReserved { get; set; }

        #endregion

        public UnPayRequest()
        {
            ChannelType = UnPayConfig.ChannelType;
            BackUrl = UnPayConfig.PayCallBack;
            CurrencyCode = UnPayConfig.CurrencyCode;
            TxnType = UnPayConfig.PayTxnType;
        }

        public override void InitOrder(object order, UnionPayAccount account)
        {
            var pOrder = order as PaymentOrder;
            if (pOrder == null)
                throw new InvalidOperationException("订单数据异常");
            CertId = Cert.SerialNumber;
            MerId = account.MerId;
            OrderId = pOrder.Id;
            FrontUrl = pOrder.ReturnUrl;
            FrontFailUrl = pOrder.ReturnUrl;
            TxnAmt = (int)(pOrder.Amount * 100);
            TxnTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            PayTimeOut = pOrder.ExpireTime.ToString("yyyyMMddHHmmss");
            ReqReserved = $"{account.Version}";
        }
    }
}
