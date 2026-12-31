using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务请求及响应参数基类
    /// </summary>
    public class UmsRequestBase
    {
        /// <summary>
        /// 消息ID，原样返回  max =64
        /// </summary>
        [HttpParam("msgId")]
        [JsonProperty("msgId")]
        public string MsgId { get; set; }
        /// <summary>
        /// 消息来源
        /// </summary>
        [HttpParam("msgSrc")]
        [JsonProperty("msgSrc")]
        public string MsgSrc { get; set; }
        /// <summary>
        /// 消息类型 WXPay.jsPay:微信公众号支付
        ///trade.jsPay:支付宝
        ///qmf.jspay:全民付
        ///qmf.webPay:无卡
        ///WXPay.h5Pay：微信H5支付
        /// </summary>
        [HttpParam("msgType")]
        [JsonProperty("msgType")]
        public string MsgType { get; set; }
        /// <summary>
        /// 报文请求时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("requestTimestamp")]
        [JsonProperty("requestTimestamp")]
        public string RequestTimestamp { get; set; }
        /// <summary>
        /// 请求系统预留字段 max=255
        /// </summary>
        [HttpParam("srcReserve")]
        [JsonProperty("srcReserve")]
        public string SrcReserve { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("mid")]
        [JsonProperty("mid")]
        public string Mid { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        [HttpParam("tid")]
        [JsonProperty("tid")]
        public string Tid { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign",false)]
        [JsonProperty("sign")]
        public string Sign { get; set; }
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        [JsonIgnore]
        public string PayKey { get; set; }

        public UmsRequestBase(UmsWxPayAccount account)
        {
            Mid = account.MerId;
            MsgSrc = account.MsgSrc;
            RequestTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Tid = account.Tid;
            PayKey = account.PayKey;
            SignType = "MD5";
        }
    }
}
