using Mc.Config.Service.Client;
using Mc.Promotion.BaseRepository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.HostCore.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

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

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        #region kafka配置
        public static readonly string SystemID = "Hui_Service";
        public static readonly string SystemName = "优惠活动服务接口";
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        #endregion

        /// <summary>
        /// 卡券系统接口服务 2.0
        /// </summary>
        public static string Service_Coupon_v2 = System.Configuration.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];

        /// <summary>
        /// 
        /// </summary>
        public static string TSPAppID = System.Configuration.ConfigurationManager.AppSettings["TSP.AppID"];
        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string ParkDiscount_Service = System.Configuration.ConfigurationManager.AppSettings[nameof(ParkDiscount_Service)];
        /// <summary>
        /// 发票中心
        /// </summary>
        public static string InvoiceCenter_API = System.Configuration.ConfigurationManager.AppSettings[nameof(InvoiceCenter_API)];

        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)].ConnectionString);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), System.Configuration.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), System.Configuration.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
