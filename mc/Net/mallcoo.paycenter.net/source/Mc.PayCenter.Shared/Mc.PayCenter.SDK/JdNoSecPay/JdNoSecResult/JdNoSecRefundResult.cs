using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecRefundResult: JdNoSecResultBase
    {
        /// <summary>
        /// 商户订单号,退款请求时的商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 原商户订单号,扣款请求时的商户订单号
        /// </summary>
        [JsonProperty("originalOutTradeNo")]
        public string OriginalOutTradeNo { get; set; }
        /// <summary>
        /// 交易号，退款交易号
        /// </summary>
        [HttpParam("tradeNo")]
        [JsonProperty("tradeNo")]
        public string TradeNo { get; set; }
        /// <summary>
        /// 原交易号,扣款时的交易号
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
    }
}
