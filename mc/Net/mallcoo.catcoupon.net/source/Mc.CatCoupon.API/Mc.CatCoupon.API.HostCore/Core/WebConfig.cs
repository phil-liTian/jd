using Mc.CatCoupon.Util;
using System.Configuration;

namespace Mc.CatCoupon.API.HostCore.Core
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
        public static readonly string SystemID = "CatCoupon_Service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "猫管家发券接口服务2.0";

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
                    environmentType = Convert.ToInt32(GlobalConfigContainerUtil.Instance().Tracing.Environment);
                }
                return environmentType.Value;
            }
        }

        #endregion

        #region 配置系统配置值

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// OpenService
        /// </summary>
        public static string Service_OPService = string.Empty;

        public static string Service_LiteAppService = string.Empty;

        public static string Service_Coupon2 = string.Empty;

        #endregion

        #region 本站配置

        /// <summary>
        /// 获取用户券列表的每页最多可获取条数
        /// </summary>
        public static readonly int CouponMaxPageSize = 100;

        /// <summary>
        /// 猫管家发券消息推送图片地址
        /// </summary>
        public static string SendCoupon_WXCallback_PicUrl = GlobalConfigContainerUtil.Instance().SendCoupon_WXCallback_PicUrl.Trim();

        /// <summary>
        /// 标准版卡券C端
        /// </summary>
        public static string Site_MP_CatCoupon = GlobalConfigContainerUtil.Instance().Site_MP_CatCoupon.Trim();

        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public static string SendCoupon_WXCallback_Url2 = GlobalConfigContainerUtil.Instance().SendCoupon_WXCallback_Url2.Trim();

        #endregion

        #region 初始化配置信息

        /// <summary>
        /// 初始化配置信息
        /// </summary>
        public static void Init()
        {
            
            Service_User = GlobalConfigContainerUtil.Instance().Service_User;
            Service_OPService = GlobalConfigContainerUtil.Instance().Service_OPService;

            Service_LiteAppService = GlobalConfigContainerUtil.Instance().Service_LiteAppService;

            Service_Coupon2 = GlobalConfigContainerUtil.Instance().Service_Coupon2;
            Site_MP_CatCoupon = GlobalConfigContainerUtil.Instance().Site_MP_CatCoupon.Trim();

        }

        #endregion
    }
}
