using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖店相关配置
    /// </summary>
    public static class DouDianConfig
    {
        /// <summary>
        /// 基础url
        /// </summary>
        public static string BaseUrl => ConfigurationManager.AppSettings["DouDian_BaseUrl"];

        /// <summary>
        /// AppKey
        /// </summary>
        public static string AppKey => ConfigurationManager.AppSettings["DouDian_AppKey"];

        /// <summary>
        /// AppSecret
        /// </summary>
        public static string AppSecret => ConfigurationManager.AppSettings["DouDian_AppSecret"];


        /// <summary>
        /// 抖店特殊接口代理url（比如订单数据解密）
        /// </summary>
        public static string ProxyUrl => ConfigurationManager.AppSettings["DouDian_ProxyUrl"];
    }
}
