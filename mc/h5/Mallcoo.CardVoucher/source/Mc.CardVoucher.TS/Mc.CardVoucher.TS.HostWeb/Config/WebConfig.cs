using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.TS.HostWeb.Config
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public static class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "ts_Couponmc";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "猫酷券调度服务";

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
        /// Kafka消息队列配置信息
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #endregion

        #region 站点域名配置
        /// <summary>
        /// 用户中心接口域名
        /// </summary>
        public static string Service_User => ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 券中心接口域名
        /// </summary>
        public static string Service_Coupon => ConfigurationManager.AppSettings[nameof(Service_Coupon)];

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static string Service_UCode => ConfigurationManager.AppSettings[nameof(Service_UCode)];

        /// <summary>
        /// 消息中心服务
        /// </summary>
        public static string Service_MessageCenter => ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

        /// <summary>
        /// 团购服务
        /// </summary>
        public static string Service_Tuan => ConfigurationManager.AppSettings[nameof(Service_Tuan)];
        #endregion
    }
}