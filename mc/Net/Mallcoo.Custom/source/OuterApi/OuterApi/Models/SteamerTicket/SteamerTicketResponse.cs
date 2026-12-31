using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.HengLong
{

    public class SteamerTicketResponse: ResponseModel
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("code")]
        public override int Code { get; set; } = 0;
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("message")]
        public override string Message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("successful")]
        public bool Successful { get; set; }
    }
}