using Mc.Mobile.WebSite.Util;



namespace Mc.Park.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static readonly string SystemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_park";

        /// <summary>
        ///  MC服务商账号(艾逛文件名MP_verify_dn30gTXymwv7uTrA,wx6cee2bbcbdd9d5c9,304858ba3c3d46c672dfc3fce978d229)
        /// </summary>
        public const string MCAppid = "wx322404ef0719893d";
        public const string MCAppSecret = "c8959597a10372af98d0cdbf78a6018d";

        public const string MCAppid_Test = "wx6cee2bbcbdd9d5c9";
        public const string MCAppSecret_Test = "304858ba3c3d46c672dfc3fce978d229";
        //是否需要重新获取登陆信息的cookie键值
        public const string NeedGetKey = "NeedGetKey";

        /// <summary>
        ///  MC服务商账号授权OpenID
        /// </summary>
        public const string MCOpendID = "MCOpendID";

        //public static string IsNotifyParkTest = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IsNotifyPark"]);
        //public static string IsUseCounpTest = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IsUseCounp"]);

        /// <summary>
        /// 用户中心
        /// </summary>
        public static string SiteDomain_UserCenter = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_UserCenter"]);


        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_UserCenter = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_UserCenter"]);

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

        /// 发票中心页面域名
        /// </summary>
        public readonly static string SiteDomain_Invoice_Center = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Invoice_Center"]);


        /// 环境设置
        /// </summary>
        public readonly static string EnvironmentType = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]);

        /// kafka地址
        /// </summary>
        public readonly static string TracingLogKafkaBroker = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TracingLogKafkaBroker"]);

        /// <summary>
        /// 优惠核心
        /// </summary>
        public readonly static string SiteDomain_Discount_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Discount_API"]);
        
    }
}
