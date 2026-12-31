using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付微信公众号支付请求及响应参数基类
    /// </summary>
    public class QmfWxRequestBase
    {
        /// <summary>
        /// 消息ID，原样返回  max =64
        /// </summary>
        [HttpParam("msgId")]
        [JsonProperty("msgId")]
        public string MsgId { get; set; }
        /// <summary>
        /// 报文请求时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("requestTimestamp")]
        [JsonProperty("requestTimestamp")]
        public string RequestTimestamp { get; set; }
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
        /// 机构商户号   MINIDEFAULT
        /// </summary>
        [HttpParam("instMid")]
        [JsonProperty("instMid")]
        public string InstMid { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        [JsonIgnore]
        public string PayKey { get; set; }

        public QmfWxRequestBase(QmfWxPayAccount account)
        {
            Mid = account.MerId;
            RequestTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Tid = account.Tid;
            PayKey = account.PayKey;
            InstMid = account.InstMid;
        }
    }
}
