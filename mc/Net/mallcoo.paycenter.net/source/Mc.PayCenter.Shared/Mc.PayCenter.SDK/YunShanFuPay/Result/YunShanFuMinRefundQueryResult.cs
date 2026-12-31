using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付小程序支付退款查询返回参数
    /// </summary>
    public class YunShanFuMinRefundQueryResult: YunShanFuBaseResult, IRefundNotify
    {

        /// <summary>
        /// 查询流水号
        /// </summary>
        [HttpParam("queryId")]
        [JsonProperty("queryId")]
        public string queryId { get; set; }
        /// <summary>
        /// 交易传输时间
        /// </summary>
        [HttpParam("traceTime")]
        [JsonProperty("traceTime")]
        public string traceTime { get; set; }
        /// 清算币种
        /// </summary>
        [HttpParam("settleCurrencyCode")]
        [JsonProperty("settleCurrencyCode")]
        public string settleCurrencyCode { get; set; }
        /// <summary>
        /// 清算金额
        /// </summary>
        [HttpParam("settleAmt")]
        [JsonProperty("settleAmt")]
        public string settleAmt { get; set; }

        /// <summary>
        /// 清算日期
        /// </summary>
        [HttpParam("settleDate")]
        [JsonProperty("settleDate")]
        public string settleDate { get; set; }
        /// <summary>
        /// 系统跟踪号
        /// </summary>
        [HttpParam("traceNo")]
        [JsonProperty("traceNo")]
        public string traceNo { get; set; }
        /// <summary>
        /// 兑换日期
        /// </summary>
        [HttpParam("exchangeDate")]
        [JsonProperty("exchangeDate")]
        public string exchangeDate { get; set; }

        /// <summary>
        /// 交易币种
        /// </summary>
        [HttpParam("currencyCode")]
        [JsonProperty("currencyCode")]
        public string currencyCode { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        [HttpParam("txnAmt")]
        [JsonProperty("txnAmt")]
        public string txnAmt { get; set; }
        /// <summary>
        /// 签名公钥证书
        /// </summary>
        [HttpParam("signPubKeyCert")]
        [JsonProperty("signPubKeyCert")]
        public string signPubKeyCert { get; set; }

        /// <summary>
        /// 清算汇率
        /// </summary>
        [HttpParam("exchangeRate")]
        [JsonProperty("exchangeRate")]
        public string exchangeRate { get; set; }
        /// <summary>
        /// 收单机构代码
        /// </summary>
        [HttpParam("acqInsCode")]
        [JsonProperty("acqInsCode")]
        public string acqInsCode { get; set; }

        /// <summary>
        /// 有卡交易信息域
        /// </summary>
        [HttpParam("cardTransData")]
        [JsonProperty("cardTransData")]
        public string cardTransData { get; set; }

        /// <summary>
        /// 原交易应答码
        /// </summary>
        [HttpParam("origRespCode")]
        [JsonProperty("origRespCode")]
        public string origRespCode { get; set; }
        /// <summary>
        /// 原交易应答信息
        /// </summary>
        [HttpParam("origRespMsg")]
        [JsonProperty("origRespMsg")]
        public string origRespMsg { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [HttpParam("accNo")]
        [JsonProperty("accNo")]
        public string accNo { get; set; }
        /// <summary>
        /// 支付卡类型
        /// </summary>
        [HttpParam("payCardType")]
        [JsonProperty("payCardType")]
        public string payCardType { get; set; }
        /// <summary>
        /// 订单发送时间，YYYYMMDDhhmmss
        /// </summary>
        [HttpParam("txnTime")]
        [JsonProperty("txnTime")]
        public string txnTime { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string merId { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderId")]
        [JsonProperty("orderId")]
        public string orderId { get; set; }
        /// <summary>
        ///请求方保留域
        /// </summary>
        [HttpParam("reqReserved")]
        [JsonProperty("reqReserved")]
        public string reqReserved { get; set; }

        public RefundNotify ToNotify()
        {
            var notify = new RefundNotify
            {
                AppId = merId,
                RefundAmount = (decimal)(Convert.ToDouble(txnAmt) / 100.00),
                RefundNo =queryId,
                TransactionId = queryId,
            };
            DateTime endTime;
            if (DateTime.TryParseExact(txnTime, "yyyyMMddHHmmss", CultureInfo.CurrentCulture, DateTimeStyles.None, out endTime))
            {
                notify.TimeEnd = endTime;
            }
            return notify;
        }
    }
}
