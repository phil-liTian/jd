using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
                                                                     
namespace Mc.AppStore.ClientApp.API.HostCore.Util
{
    public static class Config
    {
        public const string SystemID = "Content_ClientApp_API";
        public const string SystemName = "内容管理客户端应用API";
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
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
        /// <summary>
        /// 商场客户端
        /// </summary>
        public static readonly string SiteDomain_MallService = System.Configuration.ConfigurationManager.AppSettings[nameof(SiteDomain_MallService)];
    }
}
