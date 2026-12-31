using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecRefundQueryResult: JdNoSecResultBase
    {
        /// <summary>
        /// 订单类型 R：退款单、 Q：正单（扣款单）
        /// </summary>
        [JsonProperty("orderType")]
        public string OrderType { get; set; }

        /// <summary>
        /// 商户订单号,交易请求时的商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 原商户订单号,退款单查询时才存在该参数
        /// </summary>
        [JsonProperty("originalOutTradeNo")]
        public string OriginalOutTradeNo { get; set; }
        /// <summary>
        /// 交易号
        /// </summary>
        [HttpParam("tradeNo")]
        [JsonProperty("tradeNo")]
        public string TradeNo { get; set; }
        /// <summary>
        /// 原交易号,退款单查询时才会返回该参数
        /// </summary>
        [JsonProperty("originalTradeNo")]
        public string OriginalTradeNo { get; set; }
        /// <summary>
        /// 订单交易金额,单位：分，大于 0
        /// </summary>
        [HttpParam("tradeAmount")]
        [JsonProperty("tradeAmount")]
        public string TradeAmount { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        [HttpParam("tradeStatus")]
        [JsonProperty("tradeStatus")]
        public string TradeStatus { get; set; }
        /// <summary>
        /// 交易失败编码，当交易状态为失败,可参考 failCode、failDesc 查看交易错误原因。
        /// </summary>
        [JsonProperty("failCode")]
        public string FailCode { get; set; }
        /// <summary>
        /// 交易失败描述
        /// </summary>
        [JsonProperty("failDesc")]
        public string FailDesc { get; set; }
        /// <summary>
        /// 交易描述
        /// </summary>
        [HttpParam("tradeSubject")]
        [JsonProperty("tradeSubject")]
        public string TradeSubject { get; set; }
        /// <summary>
        /// 交易创建时间，格 式 ： yyyyMMddHHmmss
        /// </summary>
        [JsonProperty("createDate")]
        public string CreateDate { get; set; }
        /// <summary>
        /// 交易完成时间，格 式 ： yyyyMMddHHmmss
        /// </summary>
        [JsonProperty("finishDate")]
        public string FinishDate { get; set; }
        /// <summary>
        /// 回传参数
        /// </summary>
        [JsonProperty("returnParams")]
        public string ReturnParams { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.ParseExact(FinishDate, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                AccountVersion = 0,
                Channel = channel,
                SellerId = "",
                Buyer = "",
                OutTradeNo = OutTradeNo,
                TransactionId = TradeNo,
                TradeState = "0",

            };
        }
    }
}
