using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN
{
    /// <summary>
    /// 享库存相关配置
    /// </summary>
    public static class XKCUNConfig
    {
        /// <summary>
        /// 来源（固定）
        /// </summary>
        public static string sourceType = "JingDongKeJi";

        /// <summary>
        /// 用户标识
        /// </summary>
        public static string appid = ConfigurationManager.AppSettings["xkcun_appid"];

        /// <summary>
        /// 用户标识
        /// </summary>
        public static string appsecret = ConfigurationManager.AppSettings["xkcun_appsecret"];

        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string xkcun_url = ConfigurationManager.AppSettings["xkcun_url"];
    }
}
