using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付微信公众号支付响应基类参数
    /// </summary>
    public class QmfWxResponseBase
    {
        /// <summary>
        ///平台错误码
        /// </summary>
        [HttpParam("errCode")]
        [JsonProperty("errCode")]
        public string ErrCode { get; set; }
        /// <summary>
        ///平台错误信息
        /// </summary>
        [HttpParam("errMsg")]
        [JsonProperty("errMsg")]
        public string ErrMsg { get; set; }

        /// <summary>
        /// 消息ID，原样返回  max =64
        /// </summary>
        [HttpParam("msgId")]
        [JsonProperty("msgId")]
        public string MsgId { get; set; }

        /// <summary>
        /// 请求系统预留字段 max=255
        /// </summary>
        [HttpParam("srcReserve")]
        [JsonProperty("srcReserve")]
        public string SrcReserve { get; set; }

        /// <summary>
        /// 报文响应时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("responseTimestamp")]
        [JsonProperty("responseTimestamp")]
        public string ResponseTimestamp { get; set; }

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
    }
}
