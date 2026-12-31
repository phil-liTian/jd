using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    public class AliTokenResponse: AliResponse
    {
        public AliTokenResponse()
        {
            ResponseName = "alipay_system_oauth_token_response";
        }
        [HttpParam("user_id")]
        [JsonProperty("user_id")]
        public string UserId { get; set; }
        [HttpParam("access_token")]
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        [HttpParam("expires_in")]
        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }
        [HttpParam("refresh_token")]
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }
        [HttpParam("re_expires_in")]
        [JsonProperty("re_expires_in")]
        public string ReExpiresIn { get; set; }
    }
}
