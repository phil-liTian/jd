using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.EnergyMonster
{
    public class BaseResponse : BaseResponse<string>
    {

    }
    public class BaseResponse<T> : ResponseModel<T>
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("code")]
        public override int Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("data")]
        public override T Data { get; set; }

    }
}