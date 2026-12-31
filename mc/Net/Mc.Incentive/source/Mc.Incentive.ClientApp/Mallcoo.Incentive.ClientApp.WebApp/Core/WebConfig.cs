using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Incentive.ClientApp.WebSite
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID = "incentive-m-mallcoo-cn";
        public static readonly string SystemName = "满赠系统（C端）";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_incentive";

        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 标准版lapp
        /// </summary>
        public static string Site_MP_Home = ConfigurationManager.AppSettings[nameof(Site_MP_Home)];

        /// <summary>
        /// 新版卡券C端站点
        /// </summary>
        public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)];

        /// <summary>
        /// 抽奖C端站点
        /// </summary>
        public static string Site_Lottery = ConfigurationManager.AppSettings[nameof(Site_Lottery)];

        /// <summary>
        /// 满赠服务
        /// </summary>
        public static string Service_Incentive = ConfigurationManager.AppSettings[nameof(Service_Incentive)];

        /// <summary>
        /// 服务市场（插件）服务
        /// </summary>
        public static string Service_AppStore = ConfigurationManager.AppSettings[nameof(Service_AppStore)];

        /// <summary>
        /// Home api的第二套域名，用于外网访问，跟原有的SiteDomain_Home_API区分开
        /// </summary>
        public static string SiteDomain_Home_API2 = ConfigurationManager.AppSettings[nameof(SiteDomain_Home_API2)];
        #endregion
    }
}