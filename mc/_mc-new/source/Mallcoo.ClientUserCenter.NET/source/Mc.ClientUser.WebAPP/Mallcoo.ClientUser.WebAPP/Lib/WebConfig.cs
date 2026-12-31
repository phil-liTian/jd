using System.Configuration;
using Mc.Mobile.WebSite.Util;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.WebAPP
{
    public class WebConfig
    {
        public static readonly string SystemID = "ClientUser_WebApp";
        public static readonly string SystemName = "用户中心WebApp";
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        //用户中心api
        public readonly static string SiteDomain_UserCenter_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_UserCenter_API"]);

        /// <summary>
        /// 
        /// </summary>
        public readonly static string SiteDomain_ClientUser_Service = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"]);

        ///// <summary>
        ///// MallService
        ///// </summary>
        //public readonly static string Service_MallService = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["Service_MallService"]);

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_user";

        /// <summary>
        /// Lapp地址
        /// </summary>
        public static readonly string SiteDomain_Lapp = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Lapp"]);

        /// <summary>
        /// 停车地址
        /// </summary>
        public static readonly string SiteDomain_Park = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Park"]);

        /// <summary>
        /// 团购地址
        /// </summary>
        public static readonly string SiteDomain_Tuan = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Tuan"]);

        /// <summary>
        /// 电影地址
        /// </summary>
        public static readonly string SiteDomain_Movie = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Movie"]);

        /// <summary>
        /// lapp登陆地址
        /// </summary>
        public static readonly string SiteDomain_LappCheckLogin = SiteDomain_Lapp + "user/InitAuthInfo";

        /// <summary>
        /// 猫酷微信开放平台-第三方平台AppId
        /// </summary>
        public static readonly string OpenAppId = ConfigurationManager.AppSettings["OpenAppId"];

        /// <summary>
        ///  阿里-isv_app_id
        /// </summary>
        public static readonly string Ali_ISV_Appid = ConfigurationManager.AppSettings["Ali_ISV_Appid"];
        /// <summary>
        ///  阿里-isv_app_id
        /// </summary>
        public static readonly string Ali_ISV_Appid_t = ConfigurationManager.AppSettings["Ali_ISV_Appid_t"];
        /// <summary>
        /// 内容管理API
        /// </summary>
        public static readonly string SiteDomain_Content_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Content_API"]);
        /// <summary>
        /// 500异常页面
        /// </summary>
        public static string SiteDomain_Mall500Error = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_Mall500Error"];
    }
}