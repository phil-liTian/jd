using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行支付返回基类
    /// </summary>
    public class JsbPayResponseBase
    {
        /// <summary>
        ///合作商户号
        /// </summary>
        [HttpParam("partnerId")]
        [JsonProperty("partnerId")]
        public string partnerId { get; set; }

        /// <summary>
        /// 预留字段1
        /// </summary>
        [HttpParam("field1")]
        [JsonProperty("field1")]
        public string field1 { get; set; }

        /// <summary>
        /// 预留字段2
        /// </summary>
        [HttpParam("field2")]
        [JsonProperty("field2")]
        public string field2 { get; set; }
        /// <summary>
        /// 预留字段3
        /// </summary>
        [HttpParam("field3")]
        [JsonProperty("field3")]
        public string field3 { get; set; }

        /// <summary>
        /// 应答方业务日期
        /// </summary>
        [HttpParam("respBizDate")]
        [JsonProperty("respBizDate")]
        public string respBizDate { get; set; }
        /// <summary>
        /// 响应码：000000-成功；非000000即为失败；
        /// </summary>
        [HttpParam("respCode")]
        [JsonProperty("respCode")]
        public string respCode { get; set; }
        /// <summary>
        /// 响应信息
        /// </summary>
        [HttpParam("respMsg")]
        [JsonProperty("respMsg")]
        public string respMsg { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType", false)]
        [JsonProperty("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 签名串
        /// </summary>
        [HttpParam("sign", false)]
        [JsonProperty("sign")]
        public string sign { get; set; }
        /// <summary>
        /// 请求是否成功
        /// </summary>
        public bool IsSuccess
        {
            get
            {
                return respCode== "000000";
            }
        }
    }
}
