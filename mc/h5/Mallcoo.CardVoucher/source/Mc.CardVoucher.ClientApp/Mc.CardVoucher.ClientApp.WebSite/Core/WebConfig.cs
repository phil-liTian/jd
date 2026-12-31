using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.ClientApp.WebSite
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 业务来源-券中心
        /// </summary>
        public const string BUSINESS_SOURCE_ID = "31";

        /// <summary>
        /// 数据加密Key
        /// </summary>
        public static readonly string PwdKey = "y.@3f%*x";

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "Coupon_WebApp";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "卡券系统C端";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public static readonly int CouponVerdueCount = Convert.ToInt32(ConfigurationManager.AppSettings["CouponVerdueCount"]);

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_coupon";

        /// <summary>
        /// Kafka消息队列配置信息
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        /// <summary>
        /// 抽奖前端
        /// </summary>
        public static string Site_Lottery = ConfigurationManager.AppSettings[nameof(Site_Lottery)];

        /// <summary>
        /// V3抽奖接口服务
        /// </summary>
        public static string Service_Lottery = ConfigurationManager.AppSettings[nameof(Service_Lottery)];

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 卡券接口服务
        /// </summary>
        public static string Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];

        /// <summary>
        /// 卡券接口服务2
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// 电子印章service
        /// </summary>
        public static string Service_Echoss = ConfigurationManager.AppSettings[nameof(Service_Echoss)];

        /// <summary>
        /// 猫管家service
        /// </summary>
        public static string Service_CatCoupon = ConfigurationManager.AppSettings[nameof(Service_CatCoupon)];

        /// <summary>
        /// 商场
        /// </summary>
        public static string Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// Mpauth
        /// </summary>
        public static string Service_MpAuth = ConfigurationManager.AppSettings[nameof(Service_MpAuth)];

        /// <summary>
        /// 券码导出C端API
        /// </summary>
        public static string Site_CouponCodeExport = ConfigurationManager.AppSettings[nameof(Site_CouponCodeExport)];

        /// <summary>
        /// home api的第二套域名配置，用于外网访问，跟原有的SiteDomain_Home_API（用于内网访问）区分开来
        /// </summary>
        public static string SiteDomain_Home_API2 = ConfigurationManager.AppSettings[nameof(SiteDomain_Home_API2)];
        #endregion

        /// <summary>
        /// 平台核销优惠券权限点
        /// </summary>
        public static string Client_Use_Permission = ConfigurationManager.AppSettings[nameof(Client_Use_Permission)];
    }
}