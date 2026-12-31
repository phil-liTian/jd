using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 美团授权信息ViewModel
    /// </summary>
    public class MeituanAuthInfoViewModel
    {
        /// <summary>
        /// 是否已授权
        /// </summary>
        public bool IsAuthorized { get; set; }
        /// <summary>
        /// 是否已过期
        /// </summary>
        public bool IsExpired { get; set; }
        /// <summary>
        /// 是否即将过期
        /// </summary>
        public bool IsAboutToExpired { get; set; }
        /// <summary>
        /// 美团BID（商户ID）
        /// </summary>
        public string BID { get; set; }
        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDescription { get; set; }
        /// <summary>
        /// 状态样式
        /// </summary>
        public string StatusCss { get; set; }
    }
}