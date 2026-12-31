using Mc.Mobile.WebSite.Util;

namespace Mc.Tuan.ClientApp.WebSite.Util
{
    public class WebConfig
    {
        public static readonly string SystemID = "Tuan_WebApp";
        public static readonly string SystemName = "团购WebApp";

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_tuan";   //websitekey

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string SiteDomain_ClientUser_Service = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"]);

        /// <summary>
        /// 团购API地址
        /// </summary>
        public static readonly string SiteDomain_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_API"]);

        /// <summary>
        /// 微信公众平台支付需要的地址
        /// </summary>
        public static string SiteDomain_Lapp = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Lapp"].ToString();

        public static string SiteDomain_Home= SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Home"]);
        public static string SiteDomain_Coupon= SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Coupon"]);

        public static string SiteDomain_Liteapp = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Liteapp"]);

        /// <summary>
        /// 支付域名//m{env}.mallcoo.cn/a/pay/
        /// </summary>
        public static string SiteDomain_Pay = "https://m{env}.mallcoo.cn/a/pay/";
        /// <summary>
        /// ContentAPI域名https://m{env}.mallcoo.cn/api/content/
        /// </summary>
        public static string SiteDomain_ContentAPI = "https://m{env}.mallcoo.cn/api/content/";

        /// <summary>
        /// 卡券Api地址
        /// </summary>
        public static readonly string SiteDomain_CouponAPI = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Coupon_API"]);
    }
}
