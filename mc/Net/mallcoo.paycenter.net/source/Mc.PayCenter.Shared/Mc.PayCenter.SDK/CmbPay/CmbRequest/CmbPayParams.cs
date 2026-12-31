using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 一网通支付参数
    /// </summary>
    public class CmbPayParams : ICmbRequestData
    {
        /// <summary>
        /// 请求时间,格式：yyyyMMddHHmmss 商户发起该请求的当前时间，精确到秒
        /// </summary>
        [HttpParam("dateTime")]
        [JsonProperty("dateTime")]
        public string DateTime { get; set; }

        /// <summary>
        /// 分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        [JsonProperty("branchNo")]
        public string BranchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        [JsonProperty("merchantNo")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 订单日期,格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 金额，格式：xxxx.xx 固定两位小数，最大11位整数
        /// </summary>
        [HttpParam("amount")]
        [JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 过期时间跨度，必须为大于零的整数，单位为分钟
        /// </summary>
        [HttpParam("expireTimeSpan")]
        [JsonProperty("expireTimeSpan")]
        public string ExpireTimeSpan { get; set; }

        /// <summary>
        /// 商户接收成功支付结果通知的地址
        /// </summary>
        [HttpParam("payNoticeUrl")]
        [JsonProperty("payNoticeUrl")]
        public string PayNoticeUrl { get; set; }

        /// <summary>
        /// 成功支付结果通知附加参数,该参数在发送成功支付结果通知时，将原样返回商户注意
        /// </summary>
        [HttpParam("payNoticePara")]
        [JsonProperty("payNoticePara")]
        public string PayNoticePara { get; set; }

        /// <summary>
        /// 成功页返回商户地址
        /// </summary>
        [HttpParam("returnUrl")]
        [JsonProperty("returnUrl")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 商户取得的客户IP，如果有多个IP用逗号”,”分隔
        /// </summary>
        [HttpParam("clientIP")]
        [JsonProperty("clientIP")]
        public string ClientIP { get; set; }

        /// <summary>
        /// 允许支付的卡类型，默认对支付卡种不做限制，储蓄卡和信用卡均可支付
        /// </summary>
        [HttpParam("cardType")]
        [JsonProperty("cardType")]
        public string cardType { get; set; }

        /// <summary>
        /// 客户协议号
        /// </summary>
        [HttpParam("agrNo")]
        [JsonProperty("agrNo")]
        public string AgrNo { get; set; }

        /// <summary>
        /// 协议开通请求流水号，开通协议时必填。
        /// </summary>
        [HttpParam("merchantSerialNo")]
        [JsonProperty("merchantSerialNo")]
        public string MerchantSerialNo { get; set; }

        /// <summary>
        /// 商户用户ID,用于标识商户用户的唯一ID
        /// </summary>
        [HttpParam("userID")]
        [JsonProperty("userID")]
        public string UserID { get; set; }

        /// <summary>
        /// 商户用户的手机号
        /// </summary>
        [HttpParam("mobile")]
        [JsonProperty("mobile")]
        public string Mobile { get; set; }


        /// <summary>
        ///  经度，商户app获取的手机定位数据，如30.949505
        /// </summary>
        [HttpParam("lon")]
        [JsonProperty("lon")]
        public string lon { get; set; }

        /// <summary>
        /// 纬度，商户app获取的手机定位数据，如50.949506
        /// </summary>
        [HttpParam("lat")]
        [JsonProperty("lat")]
        public string lat { get; set; }

        /// <summary>
        /// 风险等级,用户在商户系统内风险等级标识
        /// </summary>
        [HttpParam("riskLevel")]
        [JsonProperty("riskLevel")]
        public string riskLevel { get; set; }

        /// <summary>
        /// 成功签约结果通知附加参数,该参数在发送成功签约结果通知时，将原样返回商户
        /// </summary>
        [HttpParam("signNoticePara")]
        [JsonProperty("signNoticePara")]
        public string signNoticePara { get; set; }

        /// <summary>
        /// 扩展信息，json格式写入的扩展信息
        /// </summary>
        [HttpParam("extendInfo")]
        [JsonProperty("extendInfo")]
        public string extendInfo { get; set; }

        /// <summary>
        /// 扩展信息的加密算法,扩展信息加密类型，取值为RC4或DES
        /// </summary>
        [HttpParam("extendInfoEncrypType")]
        [JsonProperty("extendInfoEncrypType")]
        public string extendInfoEncrypType { get; set; }


        /// <summary>
        /// 成功签约结果通知地址,首次签约，必填。商户接收成功签约结果通知的地址。
        /// </summary>
        [HttpParam("signNoticeUrl")]
        [JsonProperty("signNoticeUrl")]
        public string SignNoticeUrl { get; set; }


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
            AgrNo = "CMB" + order.MallId + _userid;
            MerchantSerialNo = now.Ticks.ToString();
            OrderNo = order.Id;
            Amount = order.Amount.ToString();
            ExpireTimeSpan = Math.Floor((order.ExpireTime - now).TotalMinutes + 1).ToString();
            PayNoticeUrl = Util.GlobalConfigContainerUtil.Instance().CmbPayNoticeUrl;
            ReturnUrl = Util.GlobalConfigContainerUtil.Instance().ReturnUrl;
            SignNoticeUrl = Util.GlobalConfigContainerUtil.Instance().CmbSignNoticeUrl;
            PayNoticePara = order.AccountId + "|" + order.PayAccountVersion;
            ClientIP = "127.0.0.1";
            cardType = "";
            Mobile = "";
            lon = "";
            lat = "";
            riskLevel = "";
            signNoticePara = order.MallId + "|" + order.AccountId + "|" + order.PayAccountVersion;//mallid|accountid|accountVersion
            extendInfo = "";
            extendInfoEncrypType = "";
            UserID = _userid;//这个接口肯定是为了完成签约回调，后续会按照流水号进行查询
        }
    }
}
