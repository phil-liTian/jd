using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.Export.HostWeb.Config
{
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "ts_coupon_export";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "券数据导出服务";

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

        /// <summary>
        /// 券中心服务域名
        /// </summary>
        internal static string Service_Coupon2 => ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// 后台登录验证域名
        /// </summary>
        internal static string Service_MPAuth => ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
    }
}