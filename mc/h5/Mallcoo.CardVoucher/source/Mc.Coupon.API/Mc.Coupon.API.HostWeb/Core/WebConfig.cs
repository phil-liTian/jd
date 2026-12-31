using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Coupon.API.HostCore.Core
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
        public static readonly string SystemID = "Couponmc_Service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "券系统接口服务2.0";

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

        #region 配置系统配置值

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static string Service_UCode = ConfigurationManager.AppSettings[nameof(Service_UCode)];

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// Service_Mall
        /// </summary>
        public static string Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// OpenService
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        #endregion

        #region 本站配置

        /// <summary>
        /// 核销检查接口最大返回数据数量
        /// </summary>
        public static int CheckVCode_API_MAXData = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(CheckVCode_API_MAXData)]);

        /// <summary>
        /// 批量接口每次最多处理数据的数量
        /// </summary>
        public static int BatchAPIMaxCount = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(BatchAPIMaxCount)]);

        ///// <summary>
        ///// 获取用户券列表的每页最多可获取条数
        ///// </summary>
        //public static readonly int CouponMaxPageSize = 100;

        /// <summary>
        /// 批量增加第三方券码接口，一次支持的最多新增数量
        /// </summary>
        public static int ThirdPartyVCodeAddMaxCount = int.Parse(ConfigurationManager.AppSettings[nameof(ThirdPartyVCodeAddMaxCount)]);

        /// <summary>
        /// 批量查询券码状态，一次支持的最多查询数量
        /// </summary>
        public static int GetBatchUseStateByVCodeMaxCount = int.Parse(ConfigurationManager.AppSettings[nameof(GetBatchUseStateByVCodeMaxCount)]);

        /// <summary>
        /// 猫管家发券消息推送图片地址
        /// </summary>
        public static string SendCoupon_WXCallback_PicUrl = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_PicUrl)].Trim();

        /// <summary>
        /// 标准版卡券C端
        /// </summary>
        public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)].Trim();

        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public static string SendCoupon_WXCallback_Url2 = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Url2)].Trim();

        /// <summary>
        /// 发券接口一次最多发放的卡券数量
        /// </summary>
        public static int SendCouponMaxCount = int.Parse(ConfigurationManager.AppSettings[nameof(SendCouponMaxCount)].Trim());

        #region Hangfire相关配置

        #region 领取转赠接口后续流程补全任务
        /// <summary>
        /// 转赠领取接口后续流程补全任务Hangfire_AppID
        /// </summary>
        public static string Hangfire_AppID_ReceiveDonationFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_AppID_ReceiveDonationFollowUpTask)];

        /// <summary>
        /// 转赠领取接口后续流程补全任务Hangfire_Route
        /// </summary>
        public static string Hangfire_Route_ReceiveDonationFollowUpTask => ConfigurationManager.AppSettings[nameof(Hangfire_Route_ReceiveDonationFollowUpTask)];
        #endregion

        #endregion

        #endregion
    }
}
