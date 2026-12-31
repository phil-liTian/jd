using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
                                                                     
namespace Mc.Custom.ClientApp.API.HostCore.Util
{
    public static class Config
    {
        public const string SystemID = "Custom_ClientApp_API";
        public const string SystemName = "定制站点客户端应用API";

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
    }
}
