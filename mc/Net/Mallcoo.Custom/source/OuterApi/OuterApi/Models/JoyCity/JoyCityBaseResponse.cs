using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace OuterApi.Models.JoyCity
{
    public class JoyCityBaseResponse : ResponseModel, IAPISign
    {
        [IgnoreAPISign]
        [IgnoreDataMember]
        public override int Code { get; set; }
        [JsonProperty("code")]
        public int JoyCityCode { get; set; }
        public int result_code { get; set; }
        public long timestamp { get; set; }
        [IgnoreAPISign]
        [JsonProperty("sign")]
        public string Sign { get; set; }

        public string Signature(string appSecret)
        {
            Sign = Util.SignHelper.JoyCitySign(this, appSecret);
            return Sign;
        }
    }

    public class JoyCityBaseResponseWithMsg : JoyCityBaseResponse
    {
        public string result_msg { get; set; }
    }
}