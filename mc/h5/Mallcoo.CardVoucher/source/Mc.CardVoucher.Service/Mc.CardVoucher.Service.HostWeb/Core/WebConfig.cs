using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.CardVoucher.Service.HostCore.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "CardVoucher_Service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "卡券系统服务接口";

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

        #endregion

        /// <summary>
        /// Kafka消息队列配置信息
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #region 本站配置

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static readonly string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"].Trim();

        /// <summary>
        /// 项目存放路径
        /// </summary>
        public static readonly string ProjectPath = ConfigurationManager.AppSettings["ProjectPath"].Trim();

        /// <summary>
        /// 猫管家发券消息推送标题
        /// </summary>
        public static string SendCoupon_WXCallback_Title = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Title)].Trim();

        /// <summary>
        /// 猫管家发券消息推送图片地址
        /// </summary>
        public static string SendCoupon_WXCallback_PicUrl = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_PicUrl)].Trim();

        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public static string SendCoupon_WXCallback_Url = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Url)].Trim();

        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public static string SendCoupon_WXCallback_Url2 = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Url2)].Trim();

        /// <summary>
        /// 卡券地址
        /// </summary>
       // public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)].Trim();

        /// <summary>
        /// 猫管家发券消息推送描述
        /// </summary>
        public static string SendCoupon_WXCallback_Desc = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Desc)].Trim();

        /// <summary>
        /// 批量接口每次最多处理数据的数量
        /// </summary>
        public static int BatchAPIMaxCount = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(BatchAPIMaxCount)].Trim());

        #endregion

        #region 配置系统配置值

        /// <summary>
        /// 图片服务器地址
        /// </summary>
        public static string Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static string Service_UCode = ConfigurationManager.AppSettings[nameof(Service_UCode)];

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// OpenService
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        /// <summary>
        /// 标准版lapp
        /// </summary>
        public static string Site_MP_Home = ConfigurationManager.AppSettings[nameof(Site_MP_Home)];

        /// <summary>
        /// 标准版抽奖
        /// </summary>
        public static string Site_Lottery = ConfigurationManager.AppSettings[nameof(Site_Lottery)];

        /// <summary>
        /// V3抽奖接口服务
        /// </summary>
        public static string Service_Lottery = ConfigurationManager.AppSettings[nameof(Service_Lottery)];

        /// <summary>
        /// 标准版卡券C端
        /// </summary>
        public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)];

        /// <summary>
        /// 卡券V2接口地址
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        #endregion

        static WebConfig()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }
    }
}
