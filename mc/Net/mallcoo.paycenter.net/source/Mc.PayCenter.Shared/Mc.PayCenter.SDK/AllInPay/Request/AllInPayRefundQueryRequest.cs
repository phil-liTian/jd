using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    /// <summary>
    /// 通联支付退款查询请求体
    /// </summary>
    public class AllInPayRefundQueryRequest: AllInPayBaseRequest
    {
        public AllInPayRefundQueryRequest(RefundOrder order, AllInPayAccount account) : base(account)
        {
            Reqsn = order.Id;
            Randomstr = Guid.NewGuid().ToString("N");   //32位字符串
        }
        /// <summary>
        /// 商户订单号，商户的交易订单号
        /// </summary>
        [HttpParam("reqsn")]
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }

        /// <summary>
        /// 平台交易流水,支付的收银宝平台流水
        /// </summary>
        [HttpParam("trxid")]
        [JsonProperty("trxid")]
        public string Trxid { get; set; }

        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [HttpParam("randomstr")]
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }
    }
}
