using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付小程序支付退款请求参数
    /// </summary>
    public class YunShanFuMinRefundData : YunShanFuBaseData
    {
        /// <summary>
        /// 后台通知地址
        /// </summary>
        [HttpParam("backUrl")]
        [JsonProperty("backUrl")]
        public string backUrl { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        [HttpParam("bizType")]
        [JsonProperty("bizType")]
        public string bizType { get; set; }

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
        /// 原交易查询流水号
        /// </summary>
        [HttpParam("origQryId")]
        [JsonProperty("origQryId")]
        public string origQryId { get; set; }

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
        ///证书ID
        /// </summary>
        [HttpParam("certId")]
        [JsonProperty("certId")]
        public string certId { get; set; }

        /// <summary>
        /// 保留域
        /// </summary>
        [HttpParam("reserved")]
        [JsonProperty("reserved")]
        public string reserved { get; set; }
        /// <summary>
        /// 分账域
        /// </summary>
        [HttpParam("accSplitData")]
        [JsonProperty("accSplitData")]
        public string accSplitData { get; set; }

        /// <summary>
        ///请求方保留域
        /// </summary>
        [HttpParam("reqReserved")]
        [JsonProperty("reqReserved")]
        public string reqReserved { get; set; }
        /// <summary>
        /// 	终端号
        /// </summary>
        [HttpParam("termId")]
        [JsonProperty("termId")]
        public string termId { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        [HttpParam("channelType")]
        [JsonProperty("channelType")]
        public string channelType { get; set; }

        public YunShanFuMinRefundData(RefundOrder order, PaymentOrder paymentOrder, YunShanFuPayAccount account): base(account)
        {
            txnType = "04";
            txnSubType = "00";
            txnAmt = (int)(order.RefundAmount * 100);

            backUrl = GlobalConfigContainerUtil.Instance().YsfMinPayRefundNoticeUrl;
            channelType = "07";//渠道类型
            txnTime = order.CreateTime.ToString("yyyyMMddHHmmss");
            orderId = order.Id;
            bizType = "000201";
            accessType = "0";
            origQryId = paymentOrder.TransactionId;
            certId = Cert.SerialNumber;
        }
    }
}
