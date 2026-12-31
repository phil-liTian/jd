using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class JdNoSecResultBase
    {
        /// <summary>
        /// 响应码
        /// </summary>
        [HttpParam("code")]
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>
        /// 响应描述
        /// </summary>
        [HttpParam("desc")]
        [JsonProperty("desc")]
        public string Desc { get; set; }
    }
}
