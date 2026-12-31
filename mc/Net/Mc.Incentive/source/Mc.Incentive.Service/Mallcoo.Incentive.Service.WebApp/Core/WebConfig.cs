using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Incentive.Service.HostCore.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID = "Incentive_Service";
        public static readonly string SystemName = "满赠Service";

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

        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #endregion
        
        #region 配置系统配置值

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 抽奖服务V2
        /// </summary>
        public static string Service_LotteryV2 = ConfigurationManager.AppSettings[nameof(Service_LotteryV2)];

        /// <summary>
        /// 卡券新接口服务
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// common service
        /// </summary>
        public static string Service_Common = ConfigurationManager.AppSettings[nameof(Service_Common)];

        #endregion
        
    }
}
