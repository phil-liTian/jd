using Mc.Gift.BaseRepository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.ClientApp.API.HostCore.Util
{
    public static class Config
    {
        public const string SystemID = "Gift_ClientApp_API";
        public const string SystemName = "礼品兑换客户端应用API";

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

        #region 初始化配置信息

        /// <summary>
        /// 初始化配置信息
        /// </summary>
        public static void Init()
        {
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigurationManager.AppSettings["MongoDB_SP_Gift"]);
        }

        #endregion
    }
}
