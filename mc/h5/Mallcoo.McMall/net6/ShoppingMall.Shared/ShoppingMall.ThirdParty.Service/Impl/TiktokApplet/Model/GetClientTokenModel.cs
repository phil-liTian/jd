using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 获取应用授权调用凭证
    /// </summary>
    public class GetClientTokenModel: TiktokAppletBaseModel
    {
        /// <summary>
        /// client_token 接口调用凭证超时时间，单位（秒）
        /// </summary>
        [JsonProperty(propertyName: "expires_in")]
        public long ExpiresIn { get; set; }

        /// <summary>
        /// client_token 接口调用凭证
        /// </summary>
        [JsonProperty(propertyName: "access_token")]
        public string AccessToken { get; set; }

    }
}
