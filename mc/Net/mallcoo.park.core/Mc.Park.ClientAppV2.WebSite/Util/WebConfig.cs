using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Park_WebApp";
        public static readonly string SystemName = "停车WebApp";

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_park";

        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_Park_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Park_API"]);

        /// <summary>
        /// 标准版车场
        /// </summary>
        public static string SiteDomain_Park_WebSite = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Park_WebSite"]);

        /// 地图站点
        /// </summary>
        public static string SiteDomain_Map_WebSite = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Map_WebSite"]);

        /// <summary>
        /// API站点域名
        /// </summary>
        public readonly static string SiteDomain_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_API"]);

        /// <summary>
        /// lapp站点域名
        /// </summary>
        public readonly static string SiteDomain_Lapp = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Lapp"]);

        /// <summary>
        /// 支付中心站点域名
        /// </summary>
        public readonly static string SiteDomain_PayCenter = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PayCenter"]);

        /// <summary>
        /// 支付中心API
        /// </summary>
        public readonly static string SiteDomain_PayCenter_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PayCenter_API"]);


        /// 推荐位站点域名
        /// </summary>
        public readonly static string SiteDomain_Content_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Content_API"]);
    }
}
