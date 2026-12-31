using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    public class AllInPayUnifiedResponse : AllInPayBaseResponse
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
        /// 收银宝平台的交易流水号
        /// </summary>
        [JsonProperty("trxid")]
        public string Trxid { get; set; }
        /// <summary>
        /// 渠道平台交易单号,例如微信,支付宝平台的交易单号
        /// </summary>
        [JsonProperty("chnltrxid")]
        public string Chnltrxid { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }
        /// <summary>
        /// 商户交易单号
        /// </summary>
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }
        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }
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
        /// 支付串,js支付则返回json字符串
        /// </summary>
        [JsonProperty("payinfo")]
        public string Payinfo { get; set; }
  
    }



    //public class Payinfo
    //{

    //}

}
