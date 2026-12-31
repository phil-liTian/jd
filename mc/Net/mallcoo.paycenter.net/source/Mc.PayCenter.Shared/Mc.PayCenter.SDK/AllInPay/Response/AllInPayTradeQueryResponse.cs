using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    /// <summary>
    /// 通联支付查询响应
    /// </summary>
    public class AllInPayTradeQueryResponse: AllInPayBaseResponse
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
        /// 交易单号,收银宝平台的交易流水号
        /// </summary>
        [JsonProperty("trxid")]
        public string Trxid { get; set; }
        /// <summary>
        /// 渠道平台交易单号,例如微信,支付宝平台的交易单号
        /// </summary>
        [JsonProperty("chnltrxid")]
        public string Chnltrxid { get; set; }
        /// <summary>
        /// 商户订单号,商户的交易订单号
        /// </summary>
        [JsonProperty("reqsn")]
        public string Reqsn { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [JsonProperty("trxcode")]
        public string Trxcode { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [JsonProperty("trxamt")]
        public string Trxamt { get; set; }
        /// <summary>
        ///交易状态
        /// </summary>
        [JsonProperty("trxstatus")]
        public string Trxstatus { get; set; }
        /// <summary>
        ///支付平台用户标识
        /// </summary>
        [JsonProperty("acct")]
        public string Acct { get; set; }

        /// <summary>
        /// 交易完成时间,yyyyMMddHHmmss
        /// </summary>
        [JsonProperty("fintime")]
        public string Fintime { get; set; }

        /// <summary>
        /// 随机字符串,商户自行生成的随机字符串
        /// </summary>
        [JsonProperty("randomstr")]
        public string Randomstr { get; set; }
        /// <summary>
        /// 错误原因,失败的原因说明
        /// </summary>
        [JsonProperty("errmsg")]
        public string Errmsg { get; set; }
        /// <summary>
        ///	渠道子商户号
        /// </summary>
        [JsonProperty("cmid")]
        public string Cmid { get; set; }
        /// <summary>
        ///渠道号,仅微信交易有效
        /// </summary>
        [JsonProperty("chnlid")]
        public string Chnlid { get; set; }

        /// <summary>
        ///原交易金额，与请求字段trxamt值一致
        /// </summary>
        [JsonProperty("initamt")]
        public string Initamt { get; set; }
        /// <summary>
        /// 手续费
        /// </summary>
        [JsonProperty("fee")]
        public string fee { get; set; }

        /// <summary>
        ///渠道信息，仅返回云闪付/微信/支付宝的渠道信息
        /// </summary>
        [JsonProperty("chnldata")]
        public string Chnldata { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }
    }
}
