using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇通知参数
    /// </summary>
    public class InJoyPayNotify : IPayNotify
    {
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("merchantNo")]
        [JsonProperty("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 签名类型,仅支持RSA
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string signType { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string sign { get; set; }
        /// <summary>
        /// 金额,分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public int orderAmount { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }
        /// <summary>
        /// 订单状态说明
        /// </summary>
        [HttpParam("orderStatusMsg")]
        [JsonProperty("orderStatusMsg")]
        public string orderStatusMsg { get; set; }

        /// <summary>
        /// 交易时间,yyyyMMddHHmmss
        /// </summary>
        [HttpParam("orderTime")]
        [JsonProperty("orderTime")]
        public string orderTime { get; set; }
        /// <summary>
        /// 完成时间,yyyyMMddHHmmss
        /// </summary>
        [HttpParam("completeTime")]
        [JsonProperty("completeTime")]
        public string completeTime { get; set; }

        /// <summary>
        /// 平台流水号
        /// </summary>
        [HttpParam("trxNo")]
        [JsonProperty("trxNo")]
        public string trxNo { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 支付账号版本
        /// </summary>
        [HttpParam("AccountVersion", false)]
        [JsonIgnore]
        public int AccountVersion { get; set; }
        /// <summary>
        /// 返回支付账号版本
        /// </summary>
        /// <returns></returns>
        public int GetAccountVersion()
        {
            return AccountVersion;
        }

        public decimal GetAmount()
        {
            return orderAmount / 100.00m;
        }

        public string GetOutTradeNo()
        {
            return orderNo;
        }
        /// <summary>
        /// 转换支付中心报文
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public PaymentNotify ToPaymentNotify(int channel)
        {
            PaymentNewNotify _notify = new PaymentNewNotify()
            {
                SellerId = merchantNo,
                Buyer = "",
                OutTradeNo = GetOutTradeNo(),
                TimeEnd = DateTime.ParseExact(completeTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                TransactionId = trxNo,
                TradeState = orderStatus,
                Channel = channel,
                AccountVersion = GetAccountVersion(),
            };
            return _notify;
        }
    }
}
