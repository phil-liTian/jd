using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Promotion.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Mall_WebApp";
        public static readonly string SystemName = "商场WebApp";

        /// <summary>
        /// 数据加密Key
        /// </summary>
        public static readonly string PwdKey = "y.@3f%*x";

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_PromotionWebApp";

        /// <summary>
        /// 本站点API
        /// </summary>
        public static string SiteDomain_API = ConfigurationManager.AppSettings["SiteDomain_API"];

        /// <summary>
        /// 本站点WebSite
        /// </summary>
        public static string SiteDomain_WebAPP = ConfigurationManager.AppSettings["SiteDomain_WebAPP"];
    }
}