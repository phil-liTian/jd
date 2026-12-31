using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 获取应用授权调用凭证
    /// </summary>
    public class GetClientTokenRequest
    {

        /// <summary>
        /// 小程序AppId 
        /// </summary>
        [JsonProperty(PropertyName = "appid")]
        public string AppId { get; set; }

        /// <summary>
        /// 应用唯一标识对应的密钥，对应小程序的app secret，可以在开发者后台获取
        /// </summary>
        [JsonProperty(PropertyName = "secret")]
        public string Secret { get; set; }

        /// <summary>
        /// 固定值“client_credential”
        /// </summary>
        [JsonProperty(PropertyName = "grant_type")]
        public string GrantType { get => "client_credential"; }
    }
}
