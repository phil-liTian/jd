using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenAPI.HostCore.Util
{
    public static class Config
    {
        public const string SystemID = "Custom_OpenAPI";
        public const string SystemName = "定制开放接口";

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

        public static string TracingLogKafkaBroker
        {
            get
            {
                return ConfigurationManager.AppSettings["TracingLogKafkaBroker"];
            }
        }
        

        /// <summary>
        /// 悦商签名key
        /// </summary>
        public static string YS_SIGN_KEY = "YS_SIGN_KEY";
    }
}
