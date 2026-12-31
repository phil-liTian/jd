using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayRenfundRequest : PaPayBase
    {
        [HttpParam("transType")]
        public string TransType { get; set; }
        [HttpParam("bizType")]
        public string BizType { get; set; }
        [HttpParam("merchantId")]
        public string MerchantId { get; set; }
        [HttpParam("platMerchantId")]
        public string PlatMerchantId { get; set; }
        [HttpParam("backEndUrl")]
        public string BackEndUrl { get; set; }
        [HttpParam("frontEndUrl")]
        public string FrontEndUrl { get; set; }
        [HttpParam("orderTime")]
        public string OrderTime { get; set; }
        [HttpParam("sameOrderFlag")]
        public string SameOrderFlag { get; set; }
        [HttpParam("mercOrderNo")]
        public string MercOrderNo { get; set; }
        [HttpParam("origMercOrderNo")]
        public string OrigMercOrderNo { get; set; }
        [HttpParam("origOrderTraceNo")]
        public string OrigOrderTraceNo { get; set; }
        [HttpParam("merchantTransDesc")]
        public string MerchantTransDesc { get; set; }
        [HttpParam("language")]
        public string Language { get; set; }
        [HttpParam("orderAmount")]
        public int OrderAmount { get; set; }
        [HttpParam("orderCurrency")]
        public string OrderCurrency { get; set; }
        [HttpParam("transTimeout")]
        public string TransTimeOut { get; set; }
        [HttpParam("mercRetrunPara")]
        public string MercRetrunPara { get; set; }
        [HttpParam("businessScene")]
        public string BusinessScene { get; set; }
        [HttpParam("merReserved")]
        public string MerReserved { get; set; }
        [HttpParam("riskInfo")]
        public string RiskInfo { get; set; }

        public PaPayRenfundRequest()
        {
            TransType = "002";
            BizType = "000003";
            SameOrderFlag = "N";
            OrderCurrency = "CNY";
        }

        public override void InitOrder(object order, PaPayAccount account)
        {
            var rOrder = order as RefundOrder;
            if(rOrder==null)
                throw  new Exception("退款单数据异常");
            MerchantId = account.MerId;
            OrderTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            MercOrderNo = rOrder.Id;
            OrigMercOrderNo = rOrder.PayOrderId;
            OrigOrderTraceNo = rOrder.TransactionId;
            //2017-6-21 不再传订单描述，以免超出长度报错
            var des = rOrder.RefundDes;
            if (!string.IsNullOrEmpty(des))
            {
                var patern = @"&|=|{|}|\[|\]|\?";
                des = new Regex(patern).Replace(des, "");
                if (des.Length > 100)
                {
                    des = des.Substring(0, 100);
                }
            }
            MerchantTransDesc = string.IsNullOrWhiteSpace(des)?null:des;
            OrderAmount = (int)(rOrder.RefundAmount*100);
            BackEndUrl = GlobalConfigContainerUtil.Instance().PaPayNotifyUrl;
            FrontEndUrl = GlobalConfigContainerUtil.Instance().PaPayResultUrl.Replace("{mid}", rOrder.MallId.ToString());

        }
    }
}
