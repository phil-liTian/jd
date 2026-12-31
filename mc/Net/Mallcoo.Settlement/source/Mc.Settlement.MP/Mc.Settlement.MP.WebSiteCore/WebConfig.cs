using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Settlement.MP.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Mall_MP";
        public static readonly string SystemName = "商场MP";

        /// <summary>
        /// MP静态资源地址
        /// </summary>
        public static string SiteDomain_MPStatic = ConfigurationManager.AppSettings["SiteDomain_MPStatic"];
        /// <summary>
        /// res
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// <summary>
        /// PMSN后台
        /// </summary>
        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"];

        public static string SiteDomain_Mall = ConfigurationManager.AppSettings["SiteDomain_Mall"];
        public static string SiteDomain_PayCenter = ConfigurationManager.AppSettings["SiteDomain_PayCenter"];
        public static string SiteDomain_Transfer = ConfigurationManager.AppSettings["SiteDomain_Transfer"];
        public static string AppID = ConfigurationManager.AppSettings["AppID"];

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType= ConfigurationManager.AppSettings["EnvironmentType"];

        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
    }
}