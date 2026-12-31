using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    public class AllInPayRefundResponse: AllInPayBaseResponse
    {
        /// <summary>
        /// 实际交易的商户号
        /// </summary>
        [JsonProperty("cusid")]
        public string CusId { get; set; }

        /// <summary>
        /// 平台分配的APPID
        /// </summary>
        [JsonProperty("appid")]
        public string Appid { get; set; }
        /// <summary>
        /// 交易单号，收银宝平台的退款交易流水号
        /// </summary>
        [JsonProperty("trxid")]
        public string Trxid { get; set; }

        /// <summary>
        /// 商户订单号，商户的退款交易订单号
        /// </summary>
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        [JsonProperty("trxstatus")]
        public string Trxstatus { get; set; }


        /// <summary>
        /// 交易完成时间,yyyyMMddHHmmss
        /// </summary>
        [JsonProperty("fintime")]
        public string Fintime { get; set; }

        /// <summary>
        /// 错误原因,失败的原因说明
        /// </summary>
        [JsonProperty("errmsg")]
        public string Errmsg { get; set; }

        /// <summary>
        /// 手续费
        /// </summary>
        [JsonProperty("fee")]
        public string fee { get; set; }

        /// <summary>
        /// 交易类型
        /// </summary>
        [JsonProperty("trxcode")]
        public string Trxcode { get; set; }
        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }
    }
}
