using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.HengLong
{

    public class HengLongFloorLockResponse : ResponseModel
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("errCode")]
        public string errCode { get; set; } = "0";
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("errMsg")]
        public override string Message { get; set; }
    }
}