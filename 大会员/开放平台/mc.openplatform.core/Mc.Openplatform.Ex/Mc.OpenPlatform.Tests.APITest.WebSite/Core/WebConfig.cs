using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.Tests.APITest.WebSite
{
    public class WebConfig
    {
        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        private static int? environmentType;

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType
        {
            get
            {
                if (!environmentType.HasValue)
                {
                    environmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }
        /// <summary>
        /// C端用户授权域名
        /// </summary>
        public static string Site_Client_OAuth { get; set; }
        /// <summary>
        /// 后台用户授权域名
        /// </summary>
        public static string Site_Mp_OAuth { get; set; }

        public static void Init()
        {
            Site_Client_OAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Client_OAuth)];
            Site_Mp_OAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Mp_OAuth)];
        }
    }
}