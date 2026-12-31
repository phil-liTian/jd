using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 获取所有商场的公众号的openid
    /// </summary>
    public class GetWxGroupOpenIdsModel
    {
        /// <summary>
        /// 集团相关数据
        /// </summary>
        public List<WxOpenIdModelForGroup> Groups { get; set; }
    }

    /// <summary>
    /// 公众号openid和所属mallid
    /// </summary>
    public class WxOpenIdModelForGroup
    {
        /// <summary>
        /// 商场MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 公众号openid
        /// </summary>
        public string OpenId { get; set; }
    }
}