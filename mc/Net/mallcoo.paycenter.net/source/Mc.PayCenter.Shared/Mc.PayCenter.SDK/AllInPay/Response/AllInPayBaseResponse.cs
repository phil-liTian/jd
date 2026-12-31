using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{

    /// <summary>
    /// 通联支付返回基础类
    /// </summary>
    public class AllInPayBaseResponse
    {
        /// <summary>
        /// 返回码
        /// </summary>
        [HttpParam("retcode")]
        [JsonProperty("retcode")]
        public string Retcode { get; set; }
        /// <summary>
        /// 返回码说明
        /// </summary>
        [HttpParam("retmsg")]
        [JsonProperty("retmsg")]
        public string Retmsg { get; set; }
    }
}
