using Mc.Mobile.WebSite.Util;

namespace Mc.PayCenter.ClientApp.WebSite
{
    public static class WebConfig
    {
        public static readonly string SystemID = "PayCenter_WebApp";
        public static readonly string SystemName = "支付中心WebSite";
        public static readonly string Cookie_AliOpenID = "_pay_ali_authId";//通用支付宝userid，注意所有的mall使用一个appid来获取的此userid
        public static readonly string Enviroment = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_paycenter";

        /// <summary>
        /// 支付API地址
        /// </summary>
        public static readonly string SiteDomain_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_API"]);

        public static readonly string SiteDomain_Home = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Home"]);
    }
}
