using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay.Response
{
    /// <summary>
    /// 通联支付分账返回基础类
    /// </summary>
    public class AllInBaseResponse<T>
    {
        /// <summary>
        /// 返回码
        /// </summary>
        [HttpParam("m")]
        [JsonProperty("m")]
        public string Code { get; set; }
        /// <summary>
        /// 返回码说明
        /// </summary>
        [HttpParam("e")]
        [JsonProperty("e")]
        public string Msg { get; set; }
        /// <summary>
        /// 返回值
        /// </summary>
        [HttpParam("d")]
        [JsonProperty("d")]
        public T Data { get; set; }
    }
}
