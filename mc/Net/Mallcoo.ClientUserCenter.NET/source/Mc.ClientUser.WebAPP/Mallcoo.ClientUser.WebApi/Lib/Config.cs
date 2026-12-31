using System.Configuration;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.API.HostCore.Lib
{
    public static class Config
    {
        public static readonly string SystemID = "ClientUser_API";
        public static readonly string SystemName = "用户中心APP接口";
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
        
        /// <summary>
        /// cookie 时间
        /// </summary>
        public readonly static double CookieExpiresDays = 30;

        public static string SiteDomain_UserCenter = ConfigurationManager.AppSettings["SiteDomain_UserCenter"];

        public static string SiteDomain_UserCenter_API = ConfigurationManager.AppSettings["SiteDomain_UserCenter_API"];

        //public static string MallcooAPI = ConfigurationManager.AppSettings["MallcooAPI"];
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

    }
}
