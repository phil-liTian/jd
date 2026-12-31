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
    public class AllInPayCancelRequest: AllInPayBaseRequest
    {

        public AllInPayCancelRequest(RefundOrder order, AllInPayAccount account) : base(account)
        {
            Trxamt = Convert.ToInt64(order.RefundAmount * 100).ToString();
            Reqsn = order.Id;
            Oldreqsn = order.PayOrderId;
            Randomstr = Guid.NewGuid().ToString("N");   //32位字符串
            SignType = "MD5";
        }

        /// <summary>
        /// 商户退款订单号
        /// </summary>
        [HttpParam("reqsn")]
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }

        /// <summary>
        /// 交易金额，原订单金额,单位为分
        /// </summary>
        [HttpParam("trxamt")]
        [JsonProperty("trxamt")]
        public string Trxamt { get; set; }


        /// <summary>
        /// 原交易订单号,原交易的商户订单号
        /// </summary>
        [HttpParam("oldreqsn")]
        [JsonProperty("oldreqsn")]
        public string Oldreqsn { get; set; }

        /// <summary>
        /// 原交易流水,原交易的收银宝平台流水,oldreqsn和oldtrxid必填其一建议:商户如果同时拥有oldtrxid和oldreqsn,优先使用oldtrxid
        /// </summary>
        [HttpParam("oldtrxid")]
        [JsonProperty("oldtrxid")]
        public string Oldtrxid { get; set; }

        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [HttpParam("randomstr")]
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }

        /// <summary>
        /// 签名类型，MD5，RSA，SM2
        /// </summary>
        [HttpParam("signtype")]
        [JsonProperty("signtype")]
        public string SignType { get; set; }

    }
}
