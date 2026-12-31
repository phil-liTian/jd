using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.OP.Request
{
    /// <summary>
    /// 获取微信小程序AccessToken
    /// </summary>
    public class GetMiniAccessTokenRequest
    {
        /// <summary>
        /// 微信小程序AppId
        /// </summary>
        public string AppID { get; set; }
    }
}
