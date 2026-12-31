using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliTokenRequest:AliPayData<string>
    {
        public AliTokenRequest()
        {
            GrantType = "authorization_code";
            Method = "alipay.system.oauth.token";
        }
        [HttpParam("grant_type")]
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }
        [HttpParam("code")]
        [JsonProperty("code")]
        public string Code { get; set; }
        [HttpParam("refresh_token")]
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

    }
}
