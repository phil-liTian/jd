using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付统一下单请求参数（消费接口）
    /// </summary>
    public class YunShanFuMinUnifiedData:YunShanFuBaseData
    {
        /// <summary>
        /// 产品类型
        /// </summary>
        [HttpParam("bizType")]
        [JsonProperty("bizType")]
        public string bizType { get; set; }
        /// <summary>
        /// 后台通知地址
        /// </summary>
        [HttpParam("backUrl")]
        [JsonProperty("backUrl")]
        public string backUrl { get; set; }

        /// <summary>
        /// 交易币种
        /// </summary>
        [HttpParam("currencyCode")]
        [JsonProperty("currencyCode")]
        public string currencyCode { get; set; }

        /// <summary>
        /// 交易金额,单位为分
        /// </summary>
        [HttpParam("txnAmt")]
        [JsonProperty("txnAmt")]
        public int txnAmt { get; set; }

        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("txnType")]
        [JsonProperty("txnType")]
        public string txnType { get; set; }

        /// <summary>
        /// 交易子类
        /// </summary>
        [HttpParam("txnSubType")]
        [JsonProperty("txnSubType")]
        public string txnSubType { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderId")]
        [JsonProperty("orderId")]
        public string orderId { get; set; }

        /// <summary>
        /// 订单描述
        /// </summary>
        [HttpParam("orderDesc")]
        [JsonProperty("orderDesc")]
        public string orderDesc { get; set; }

        /// <summary>
        /// 二级商户代码
        /// </summary>
        [HttpParam("subMerId")]
        [JsonProperty("subMerId")]
        public string subMerId { get; set; }

        /// <summary>
        /// 二级商户简称
        /// </summary>
        [HttpParam("subMerAbbr")]
        [JsonProperty("subMerAbbr")]
        public string subMerAbbr { get; set; }

        /// <summary>
        /// 二级商户名称
        /// </summary>
        [HttpParam("subMerName")]
        [JsonProperty("subMerName")]
        public string subMerName { get; set; }

        /// <summary>
        ///分期付款信息域
        /// </summary>
        [HttpParam("instalTransInfo")]
        [JsonProperty("instalTransInfo")]
        public string instalTransInfo { get; set; }
        /// <summary>
        /// 前台通知地址
        /// </summary>
        [HttpParam("frontUrl")]
        [JsonProperty("frontUrl")]
        public string frontUrl { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [HttpParam("accNo")]
        [JsonProperty("accNo")]
        public string accNo { get; set; }
        /// <summary>
        ///证书ID
        /// </summary>
        [HttpParam("certId")]
        [JsonProperty("certId")]
        public string certId { get; set; }

        /// <summary>
        /// 支付卡类型
        /// </summary>
        [HttpParam("payCardType")]
        [JsonProperty("payCardType")]
        public string payCardType { get; set; }

        /// <summary>
        /// 保留域
        /// </summary>
        [HttpParam("reserved")]
        [JsonProperty("reserved")]
        public string reserved { get; set; }
        /// <summary>
        /// 发卡机构代码
        /// </summary>
        [HttpParam("issInsCode")]
        [JsonProperty("issInsCode")]
        public string issInsCode { get; set; }

        /// <summary>
        /// 分账域
        /// </summary>
        [HttpParam("accSplitData")]
        [JsonProperty("accSplitData")]
        public string accSplitData { get; set; }

        /// <summary>
        /// 风控信息域
        /// </summary>
        [HttpParam("riskRateInfo")]
        [JsonProperty("riskRateInfo")]
        public string riskRateInfo { get; set; }

        /// <summary>
        /// 控制规则
        /// </summary>
        [HttpParam("ctrlRule")]
        [JsonProperty("ctrlRule")]
        public string ctrlRule { get; set; }

        /// <summary>
        /// 默认支付方式
        /// </summary>
        [HttpParam("defaultPayType")]
        [JsonProperty("defaultPayType")]
        public string defaultPayType { get; set; }

        /// <summary>
        ///请求方保留域
        /// </summary>
        [HttpParam("reqReserved")]
        [JsonProperty("reqReserved")]
        public string reqReserved { get; set; }
        /// <summary>
        /// 银行卡验证信息及身份信息
        /// </summary>
        [HttpParam("customerInfo")]
        [JsonProperty("customerInfo")]
        public string customerInfo { get; set; }

        /// <summary>
        /// 支付超时时间，YYYYMMDDhhmmss
        /// </summary>
        [HttpParam("payTimeout")]
        [JsonProperty("payTimeout")]
        public string payTimeout { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        [HttpParam("channelType")]
        [JsonProperty("channelType")]
        public string channelType { get; set; }


        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public YunShanFuMinUnifiedData(PaymentOrder order, YunShanFuPayAccount account) : base(account)
        {
            currencyCode = "156";
            txnType = "01";
            txnSubType= "01";
            backUrl = "";
            txnAmt= (int)(order.Amount * 100);

            backUrl = GlobalConfigContainerUtil.Instance().YsfMinPayNoticeUrl;
            channelType = "08";//渠道类型

            payTimeout = order.ExpireTime.ToString("yyyyMMddHHmmss");
            txnTime = order.CreateTime.ToString("yyyyMMddHHmmss");
            orderId = order.Id;
            reqReserved = $"{account.Version}";
            certId = Cert.SerialNumber;
            bizType = "000201";
        }
    }
}
