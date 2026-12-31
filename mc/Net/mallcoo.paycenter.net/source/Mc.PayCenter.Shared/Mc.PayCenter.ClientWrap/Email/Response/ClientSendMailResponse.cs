using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientWrap
{
    public class ClientSendMailResponse
    {
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("errReason")]
        public string ErrReason { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("status")]
        public int Status { get; set; }
    }
}
