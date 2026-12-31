using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.MP.WebSite.Util
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "Coupon.Weixin_MP";
        public static readonly string SystemName = "微信券后台";

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }



        /// <summary>
        /// 标准版商场层
        /// </summary>
        public static int AppID = 5;

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 41;
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";

        /// <summary>
        /// 
        /// </summary>
        public static string SiteDomain_Passport = ConfigurationManager.AppSettings[nameof(SiteDomain_Passport)];

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// <summary>
        /// 券中心后台
        /// </summary>
        public static string SiteDomain_CouponMP = ConfigurationManager.AppSettings["SiteDomain_CouponMP"];
        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = ConfigurationManager.AppSettings["Site_Config"];

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = ConfigurationManager.AppSettings["Site_JSBasePath"];
        /// <summary>
        /// TracingKafka地址配置
        /// </summary>
        internal static string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// 微信券渠道API地址
        /// </summary>
        public static string Service_CouponWX = ConfigurationManager.AppSettings[nameof(Service_CouponWX)];
        /// <summary>
        /// 清结算中心服务地址
        /// </summary>
        public static string Service_Settlement = ConfigurationManager.AppSettings[nameof(Service_Settlement)];

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];

        /// <summary>
        /// MP地址
        /// </summary>
        public static string Site_MP = ConfigurationManager.AppSettings[nameof(Site_MP)];

        /// <summary>
        /// res资源
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings[nameof(SiteDomain_Res)];

        /// <summary>
        /// 券码导出Service站点地址
        /// </summary>
        public static string Service_CouponCodeExport = ConfigurationManager.AppSettings[nameof(Service_CouponCodeExport)];

        /// <summary>
        /// 小程序管理MP站点地址
        /// </summary>
        public static string Site_MP_Liteapp = ConfigurationManager.AppSettings[nameof(Site_MP_Liteapp)];

        /// <summary>
        /// 券码导出MP站点地址
        /// </summary>
        public static string Site_MP_CouponCodeExport = ConfigurationManager.AppSettings[nameof(Site_MP_CouponCodeExport)];


        public static string DefaultMallID = ConfigurationManager.AppSettings[nameof(DefaultMallID)];

        public static string ServerMchid = ConfigurationManager.AppSettings[nameof(ServerMchid)];

    }
}