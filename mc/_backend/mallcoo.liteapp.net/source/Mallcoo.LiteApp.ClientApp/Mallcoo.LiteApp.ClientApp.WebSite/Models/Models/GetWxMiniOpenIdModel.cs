using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 查询当前用户的openid
    /// 用来保全小程序的本身的openid额外提供的
    /// </summary>
    public class GetWxMiniOpenIdModel
    {
        /// <summary>
        /// 小程序的openid
        /// </summary>
        public string WxMiniOpenId { get; set; }

        /// <summary>
        /// 微信小程序UnionId
        /// </summary>
        public string WxMiniUnionId { get; set; }
    }
}