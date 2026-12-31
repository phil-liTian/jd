using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.AppStore.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static int AppID = 4;//项目版商场层
        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];
        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;
        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = ConfigurationManager.AppSettings["DynamicDefaultSrc2"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";

        /// <summary>
        /// Passport
        /// </summary>
        public static string SiteDomain_Passport = ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// 内容分类列表地址
        /// </summary>
        public static string ArticleCategoryListAddress = ConfigurationManager.AppSettings["ArticleCategoryListAddress"];

        /// <summary>
        /// 内容列表地址
        /// </summary>
        public static string ArticleListAddress = ConfigurationManager.AppSettings["ArticleListAddress"];

        /// <summary>
        /// 内容详情页地址
        /// </summary>
        public static string ArticleDetailAddress = ConfigurationManager.AppSettings["ArticleDetailAddress"];

        /// <summary>
        /// 前端站点
        /// </summary>
        public static string SiteDomain_Plugin = ConfigurationManager.AppSettings["SiteDomain_Plugin"];

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// PMSN后台
        /// </summary>
        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// res
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];

        /// <summary>
        /// 第三方应用24好玩
        /// </summary>
        public static string SiteDomain_ThirdPage24 = ConfigurationManager.AppSettings["SiteDomain_ThirdPage24"];

        /// <summary>
        /// 无权限页面
        /// </summary>
        public static string SiteDomain_NoAuth = ConfigurationManager.AppSettings["SiteDomain_NoAuth"];

    }
}