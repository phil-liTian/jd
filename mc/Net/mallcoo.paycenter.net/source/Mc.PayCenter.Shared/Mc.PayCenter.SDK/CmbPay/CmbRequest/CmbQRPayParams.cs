using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbQRPayParams: ICmbRequestData
    {
        /// <summary>
        /// 请求时间,格式：yyyyMMddHHmmss 商户发起该请求的当前时间，精确到秒
        /// </summary>
        [HttpParam("dateTime")]
        public string DateTime { get; set; }

        /// <summary>
        /// 分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string BranchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 订单日期,格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        public string Date { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        [HttpParam("orderNo")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 金额，格式：xxxx.xx 固定两位小数，最大11位整数
        /// </summary>
        [HttpParam("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 过期时间跨度，必须为大于零的整数，单位为分钟
        /// </summary>
        [HttpParam("expireTimeSpan")]
        public string ExpireTimeSpan { get; set; }

        /// <summary>
        /// 商户接收成功支付结果通知的地址
        /// </summary>
        [HttpParam("payNoticeUrl")]
        public string PayNoticeUrl { get; set; }

        /// <summary>
        /// 成功支付结果通知附加参数,该参数在发送成功支付结果通知时，将原样返回商户注意
        /// </summary>
        [HttpParam("payNoticePara")]
        public string PayNoticePara { get; set; }

        /// <summary>
        /// 成功页返回商户地址
        /// </summary>
        [HttpParam("returnUrl")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 商户取得的客户IP，如果有多个IP用逗号”,”分隔
        /// </summary>
        [HttpParam("clientIP")]
        public string ClientIP { get; set; }

        /// <summary>
        /// 允许支付的卡类型，默认对支付卡种不做限制，储蓄卡和信用卡均可支付
        /// </summary>
        [HttpParam("cardType")]
        public string CardType { get; set; }

        /// <summary>
        /// 二级商户编码
        /// </summary>
        [HttpParam("subMerchantNo")]
        public string SubMerchantNo { get; set; }
        /// <summary>
        /// 二级商户编码
        /// </summary>
        [HttpParam("subMerchantName")]
        public string SubMerchantName { get; set; }
        /// <summary>
        /// 二级商户名称
        /// </summary>
        [HttpParam("subMerchantTPCode")]
        public string SubMerchantTPCode { get; set; }
        /// <summary>
        /// 二级商户类型名称
        /// </summary>
        [HttpParam("subMerchantTPName")]
        public string SubMerchantTPName { get; set; }

        /// <summary>
        /// 加密类型，取值为RC4或DES
        /// </summary>
        [HttpParam("encrypType")]
        public string EncrypType { get; set; }

        /// <summary>
        /// json格式写入的加密数据
        /// </summary>
        [HttpParam("encrypData")]
        public string EncrypData { get; set; }

        void ICmbRequestData.AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            PaymentOrder order = _order as PaymentOrder;
            var now = System.DateTime.Now;
            DateTime = now.ToString("yyyyMMddHHmmss");
            BranchNo = account.BranchNo;
            MerchantNo = account.MerchantNo;
            Date = now.ToString("yyyyMMdd");
            string _userid = order.UserId.ToString();//为了可以让未登录的用户使用招行一网通情况
            if (order.UserId == 0)
            {
                _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
            }
            OrderNo = order.Id;
            Amount = order.Amount.ToString();
            ExpireTimeSpan = Math.Floor((order.ExpireTime - now).TotalMinutes + 1).ToString();
            PayNoticeUrl = Util.GlobalConfigContainerUtil.Instance().CmbQRPayNoticeUrl;
            ReturnUrl = Util.GlobalConfigContainerUtil.Instance().ReturnUrl;
            PayNoticePara = order.AccountId + "|" + order.PayAccountVersion;
            ClientIP = "127.0.0.1";
            CardType = "";
            SubMerchantName = "";
            SubMerchantNo = "";
            SubMerchantTPCode = "";
            SubMerchantTPName = "";
            EncrypType = "";
            EncrypData = "";
        }
    }
}
