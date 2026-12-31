using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.ClientApp.WebSite
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 数据加密Key
        /// </summary>
        public static readonly string PwdKey = "y.@3f%*x";

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "CatCoupon_WebApp";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "猫管家C端";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(GlobalConfigContainerUtil.Instance().Tracing.Environment);

        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public static readonly int CouponVerdueCount = Convert.ToInt32(GlobalConfigContainerUtil.Instance().CouponVerdueCount);

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_coupon";


        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = string.Empty;

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// 卡券前端站点2
        /// </summary>
        public static string Site_MP_Coupon = string.Empty;

        public static string Service_CatCoupon = string.Empty;

        public static string Service_Coupon2 = string.Empty;
        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Service_OPService = GlobalConfigContainerUtil.Instance().Service_OPService;
            Service_User = GlobalConfigContainerUtil.Instance().Service_User;
            Service_Coupon2 = GlobalConfigContainerUtil.Instance().Service_Coupon2;
            Site_MP_Coupon = GlobalConfigContainerUtil.Instance().Site_MP_Coupon;
            Service_CatCoupon = GlobalConfigContainerUtil.Instance().Service_CatCoupon;

        }

        #endregion
    }
}