using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.OP.Response
{
    /// <summary>
    /// 获取商场微信小程序AppID
    /// </summary>
    public class GetWxAppIDListModel
    {
        [JsonProperty(PropertyName = "mallIds")]
        public List<string> MallIds { get; set; }

        /// <summary>
        /// 商场微信小程序AppID
        /// </summary>
        [JsonProperty(PropertyName = "authorizer_AppId")]
        public string Authorizer_AppId { get; set; }
    }

 
}
