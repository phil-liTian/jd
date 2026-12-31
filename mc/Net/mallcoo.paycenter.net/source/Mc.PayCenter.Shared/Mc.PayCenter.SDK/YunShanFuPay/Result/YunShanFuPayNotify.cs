using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付通知报文
    /// </summary>
    public class YunShanFuPayNotify: IPayNotify
    {
        /// <summary>
        /// 查询流水号
        /// </summary>
        [HttpParam("queryId")]
        [JsonProperty("queryId")]
        public string queryId { get; set; }
        /// <summary>
        /// 交易币种
        /// </summary>
        [HttpParam("currencyCode")]
        [JsonProperty("currencyCode")]
        public string currencyCode { get; set; }

        /// <summary>
        /// 交易传输时间
        /// </summary>
        [HttpParam("traceTime")]
        [JsonProperty("traceTime")]
        public string traceTime { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("signature")]
        [JsonProperty("signature")]
        public string signature { get; set; }

        /// <summary>
        /// 签名方法
        /// </summary>
        [HttpParam("signMethod")]
        [JsonProperty("signMethod")]
        public string signMethod { get; set; }
        /// <summary>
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
        /// 应答码
        /// </summary>
        [HttpParam("respCode")]
        [JsonProperty("respCode")]
        public string respCode { get; set; }
        /// <summary>
        /// 应答信息
        /// </summary>
        [HttpParam("respMsg")]
        [JsonProperty("respMsg")]
        public string respMsg { get; set; }


        /// <summary>
        /// 兑换日期
        /// </summary>
        [HttpParam("exchangeDate")]
        [JsonProperty("exchangeDate")]
        public string exchangeDate { get; set; }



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
        /// 账号
        /// </summary>
        [HttpParam("accNo")]
        [JsonProperty("accNo")]
        public string accNo { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [HttpParam("payType")]
        [JsonProperty("payType")]
        public string payType { get; set; }

        /// <summary>
        /// 支付卡标识
        /// </summary>
        [HttpParam("payCardNo")]
        [JsonProperty("payCardNo")]
        public string payCardNo { get; set; }

        /// <summary>
        /// 支付卡类型
        /// </summary>
        [HttpParam("payCardType")]
        [JsonProperty("payCardType")]
        public string payCardType { get; set; }
        /// <summary>
        /// 支付卡名称
        /// </summary>
        [HttpParam("payCardIssueName")]
        [JsonProperty("payCardIssueName")]
        public string payCardIssueName { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string version { get; set; }
        /// <summary>
        /// 绑定标识号
        /// </summary>
        [HttpParam("bindId")]
        [JsonProperty("bindId")]
        public string bindId { get; set; }
        /// <summary>
        /// 编码方式,默认取值：UTF-8
        /// </summary>
        [HttpParam("encoding")]
        [JsonProperty("encoding")]
        public string encoding { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        [HttpParam("bizType")]
        [JsonProperty("bizType")]
        public string bizType { get; set; }
        /// <summary>
        /// 订单发送时间，YYYYMMDDhhmmss
        /// </summary>
        [HttpParam("txnTime")]
        [JsonProperty("txnTime")]
        public string txnTime { get; set; }

        /// <summary>
        /// 交易金额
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
        /// 接入类型
        /// </summary>
        [HttpParam("accessType")]
        [JsonProperty("accessType")]
        public string accessType { get; set; }
        /// <summary>
        ///请求方保留域
        /// </summary>
        [HttpParam("reqReserved")]
        [JsonProperty("reqReserved")]
        public string reqReserved { get; set; }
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

        public int GetAccountVersion()
        {
            int version;
            if (int.TryParse(reqReserved, out version))
                return version;
            return 0;
        }

        public decimal GetAmount()
        {
            return (decimal)(txnAmt / 100.00);
        }

        public string GetOutTradeNo()
        {
            return orderId;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            var notify = new PaymentNotify
            {
                AccountVersion = 0,
                Buyer = accNo,
                Channel = channel,
                OutTradeNo = orderId,
                SellerId = merId,
                TimeEnd = DateTime.Now,
                TradeState = respCode,
                TransactionId = queryId,
            };
            notify.AccountVersion = GetAccountVersion();
            DateTime time;
            if (DateTime.TryParse(txnTime, out time))
                notify.TimeEnd = time;
            return notify;
        }
    }
}
