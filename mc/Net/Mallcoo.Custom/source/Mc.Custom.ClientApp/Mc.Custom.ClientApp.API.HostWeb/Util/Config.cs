using System.Configuration;

namespace Mc.Custom.ClientApp.API.HostCore.Util
{
    public static class Config
    {
        public const string SystemID = "Custom_ClientApp_API";
        public const string SystemName = "定制站点客户端应用API";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="testvalue"></param>
        /// <param name="productValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static string GetEConfig(this string testvalue, string productValue, string defaultValue = "")
        {
            if (EnvironmentType == "0")
            {
                return testvalue;
            }
            if (EnvironmentType == "2")
            {
                return productValue;
            }
            return defaultValue;
        }
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        public static string ApiSiteUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["ApiSiteUrl"];
            }
        }

        public static string TracingLogKafkaBroker
        {
            get
            {
                return ConfigurationManager.AppSettings["TracingLogKafkaBroker"];
            }
        }

        public static string Custom_SiteDomain
        {
            get
            {
                return ConfigurationManager.AppSettings["Custom_SiteDomain"];
            }
        }

        public static string Mallcoo_SiteDomain
        {
            get
            {
                return ConfigurationManager.AppSettings["Mallcoo_SiteDomain"];
            }
        }
    }
}
