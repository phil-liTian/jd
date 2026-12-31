using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayRequest : PaPayBase
    {
        [HttpParam("transType")]
        public string TransType { get; set; }
        [HttpParam("transCode")]
        public string TransCode { get; set; }
        [HttpParam("bizType")]
        public string BizType { get; set; }
        [HttpParam("merchantId")]
        public string MerchantId { get; set; }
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
        [HttpParam("merchantTransDesc")]
        public string MerchantTransDesc { get; set; }
        [HttpParam("language")]
        public string Language { get; set; }
        [HttpParam("orderAmount")]
        public int OrderAmount { get; set; }
        [HttpParam("orderCurrency")]
        public string OrderCurrency { get; set; }
        [HttpParam("customerPAFId")]
        public string CustomerPAFId { get; set; }
        [HttpParam("transTimeout")]
        public string TransTimeOut { get; set; }
        [HttpParam("mercRetrunPara")]
        public string MercRetrunPara { get; set; }
        [HttpParam("businessScene")]
        public string BusinessScence { get; set; }
        [HttpParam("merReserved")]
        public string MerReserved { get; set; }
        [HttpParam("merReserved2")]
        public string MerReserved2 { get; set; }
        [HttpParam("riskInfo")]
        public string RiskInfo { get; set; }

        [HttpParam("cancelUrl")]
        public string CancelUrl { get; set; }
        [HttpParam("token")]
        public string Token { get; set; }

        public PaPayRequest()
        {
            TransType = "001";
            TransCode = "0001";
            BizType = "000001";
            OrderCurrency = "CNY";
        }

        public override void InitOrder(object order, PaPayAccount account)
        {
            var pOrder = order as PaymentOrder;
            if (pOrder == null)
                throw new Exception("订单数据异常");
            MerchantId = account.MerId;
            BackEndUrl = GlobalConfigContainerUtil.Instance().PaPayNotifyUrl;
            FrontEndUrl = GlobalConfigContainerUtil.Instance().PaPayResultUrl.Replace("{mid}", pOrder.MallId.ToString());
            CancelUrl = GlobalConfigContainerUtil.Instance().PaPayCancelUrl.Replace("{mid}", pOrder.MallId.ToString()) + pOrder.Id;
            OrderTime = pOrder.CreateTime.ToString("yyyyMMddHHmmss");
            SameOrderFlag = "N";
            MercOrderNo = pOrder.Id;
            //中文要特殊处理
            //订单描述先不传值，因为URL编码后长度超出100会导致支付失败
            var des = pOrder.OrderDes;
            if (!string.IsNullOrEmpty(des))
            {
                var patern = @"&|=|{|}|\[|\]|\?";
                des = new Regex(patern).Replace(des, "");
                if (des.Length > 100)
                {
                    des = des.Substring(0, 100);
                }
            }
            MerchantTransDesc = des;
            OrderAmount = (int)(pOrder.Amount * 100);
            //平安付要求超时时间字段用分钟表示
            TransTimeOut = Math.Ceiling((pOrder.ExpireTime - DateTime.Now).TotalMinutes) + "m";
            MercRetrunPara = account.Version.ToString();
            var top = new { transparentInfo = new { topDisplay = "N", topFont = account.PayName } };
            MerReserved = JsonConvert.SerializeObject(top);

        }
    }
}
