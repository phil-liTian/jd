using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Service.Core
{
    public static class WebConfig
    {
        #region WebConfig配置字段

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "shopping.service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "积分商城内部Service";

        /// <summary>
        /// 环境类型
        /// </summary>
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// Kafka
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];


        /// <summary>
        /// 项目版数据库
        /// </summary>
        public static string MongoDB_Mallcoo = string.Empty;

        /// <summary>
        /// 验签密钥
        /// </summary>
        public static string App_Secret = "shoppingmall";

        /// <summary>
        /// 支付中心
        /// </summary>
        public static string Service_PayCenter = System.Configuration.ConfigurationManager.AppSettings["Service_PayCenter"];

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = System.Configuration.ConfigurationManager.AppSettings["Service_User"];

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static readonly string SiteDomain_UniqueCodeService = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_UniqueCodeService"];

        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string Service_Coupon = System.Configuration.ConfigurationManager.AppSettings["Service_Coupon"];

        /// <summary>
        /// 小程序接口服务
        /// </summary>

        public static string LiteApp_Service = System.Configuration.ConfigurationManager.AppSettings[nameof(LiteApp_Service)];

        /// <summary>
        /// mall service
        /// </summary>
        public static string Service_Mall = System.Configuration.ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// upload3 上传接口
        /// </summary>
        public static string Site_Upload= System.Configuration.ConfigurationManager.AppSettings[nameof(Site_Upload)];

        #endregion

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            MongoDB_Mallcoo = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
            
            ConfigItem.Add(nameof(MongoDB_Mallcoo), MongoDB_Mallcoo);

            DBConfigHelp.Init(ConfigItem);
        }
    }
}