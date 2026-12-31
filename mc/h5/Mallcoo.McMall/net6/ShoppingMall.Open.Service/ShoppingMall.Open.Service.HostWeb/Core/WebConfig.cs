using System;
using System.Collections.Generic;
using ConfigurationManager=System.Configuration.ConfigurationManager;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.ExpressService.HostWeb.Core
{
    /// <summary>
    /// 获取配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string TracingLogKafkaBroker= ConfigurationManager.AppSettings["TracingLogKafkaBroker"].ToString();

        /// <summary>
        /// JDProductAppSecret
        /// </summary>
        public static readonly string JDProductAppSecret = ConfigurationManager.AppSettings["JDProductAppSecret"].ToString();

        /// <summary>
        /// JDProductAppId
        /// </summary>
        public static readonly string JDProductAppId = ConfigurationManager.AppSettings["JDProductAppId"].ToString();

        /// <summary>
        /// C端页面地址
        /// </summary>
        public static readonly string Client_Url = ConfigurationManager.AppSettings["Client_Url"].ToString();

        /// <summary>
        /// 支付中心
        /// </summary>
        public static readonly string Service_PayCenter = ConfigurationManager.AppSettings["Service_PayCenter"].ToString();

        /// <summary>
        /// 小程序服务
        /// </summary>
        public static string LiteApp_Service = ConfigurationManager.AppSettings["LiteApp_Service"];
    }
}