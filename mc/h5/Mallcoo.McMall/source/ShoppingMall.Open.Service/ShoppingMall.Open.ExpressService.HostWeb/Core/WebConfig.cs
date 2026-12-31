using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.ExpressService.HostWeb.Core
{
    /// <summary>
    /// 获取配置文件
    /// </summary>
    public class WebConfig
    {

        public static readonly string SystemID = "McMall_OpenApi";
        public static readonly string SystemName = "积分商城对外接口";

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
                    environmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }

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
        /// TSPAppID - Hangfire
        /// </summary>
        public static readonly string TSPAppID = ConfigurationManager.AppSettings["TSP.AppID"].ToString();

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