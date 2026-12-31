
using System.Configuration;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class BusWebConfig
    {
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 轻应用站点
        /// </summary>
        public static string SiteDomain_SPLapp = ConfigurationManager.AppSettings["SiteDomain_SPLapp"];
        /// <summary>
        /// 轻应用站点-我的
        /// </summary>
        public static readonly string SiteDomain_UserCenter = ConfigurationManager.AppSettings["SiteDomain_UserCenter"];

        /// <summary>
        /// 轻应用站点-停车场
        /// </summary>
        public static readonly string SiteDomain_Park = ConfigurationManager.AppSettings["SiteDomain_Park"];
        /// <summary>
        /// 轻应用站点-团购
        /// </summary>
        public static string SiteDomain_SPLappTuan = ConfigurationManager.AppSettings["SiteDomain_SPLappTuan"];
        /// <summary>
        /// 轻应用站点-电影
        /// </summary>
        public static string SiteDomain_SPLappMovie = ConfigurationManager.AppSettings["SiteDomain_SPLappMovie"];
        /// <summary>
        /// 轻应用站点-标准版抽奖
        /// </summary>
        public static string SiteDomain_SPLuckDraw = ConfigurationManager.AppSettings["SiteDomain_SPLappLuckDraw"];
        /// <summary>
        /// 轻应用站点-内容管理
        /// </summary>
        public static string SiteDomain_LappContent = ConfigurationManager.AppSettings["SiteDomain_LappContent"];

        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];
        /// <summary>
        /// 项目版CMS站点地址
        /// </summary>
        public static string SiteDomain_CMS_XMB = ConfigurationManager.AppSettings["SiteDomain_CMS_XMB"].Trim();

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// Api
        /// </summary>
        public static string Mallcoo_API = ConfigurationManager.AppSettings["mallcoo_api"];

        /// <summary>
        /// 游戏
        /// </summary>
        public static string Lottery = ConfigurationManager.AppSettings["Lottery"];

        /// <summary>
        /// 游戏后台
        /// </summary>
        public static string SiteDomain_Lottery = ConfigurationManager.AppSettings["SiteDomain_Lottery"];

        /// pmsn站点
        /// </summary>
        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan = ConfigurationManager.AppSettings["SiteDomain_Tuan"];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string Service_Pay = ConfigurationManager.AppSettings["Service_Pay"];

        /// <summary>
        /// MP站点
        /// </summary>
        public static string Site_MP_Home = ConfigurationManager.AppSettings["Site_MP_Home"];

        /// <summary>
        /// SiteDomain_Hui
        /// </summary>
        public static string SiteDomain_Hui = ConfigurationManager.AppSettings["SiteDomain_Hui"];

        /// <summary>
        /// SendCoupon_WXCallback_Url
        /// </summary>
        public static string SendCoupon_WXCallback_Url = ConfigurationManager.AppSettings["SendCoupon_WXCallback_Url"];

        /// <summary>
        /// 标准版轻应用网站地址
        /// </summary>
        public static string SPLapp = ConfigurationManager.AppSettings["SPLapp"];
        /// <summary>
        /// 轻应用站点-标准版抽奖
        /// </summary>
        public static string SiteDomain_SPLappLuckDraw = ConfigurationManager.AppSettings["SiteDomain_SPLappLuckDraw"];
    }
}