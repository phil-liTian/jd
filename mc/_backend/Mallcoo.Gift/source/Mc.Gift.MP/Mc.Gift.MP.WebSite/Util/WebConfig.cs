using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static int AppID = 2;//项目版商场层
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
        /// 口碑
        /// </summary>
        public static string SiteDomain_MPKouBei = ConfigurationManager.AppSettings["SiteDomain_MPKouBei"];
        /// <summary>
        /// 标准页面的域名
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 礼品兑换域名
        /// </summary>
        public static string SiteDomain_Gift = ConfigurationManager.AppSettings["SiteDomain_Gift"];

        /// <summary>
        /// 资源文件域名
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];

        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// 登录站点url地址 
        /// </summary>
        public static string SiteDomain_Passport = ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// 内容管理的域名
        /// </summary>

        public static string SiteDomain_Content= ConfigurationManager.AppSettings["SiteDomain_Content"];

        /// <summary>
        /// 标准后台Res站点域名
        /// </summary>
        public static string SiteDomain_MP_Res = ConfigurationManager.AppSettings["SiteDomain_MP_Res"];

        /// <summary>
        /// 场景值
        /// </summary>
        public static string AIGC_ScenarioIdNo= ConfigurationManager.AppSettings["AIGC_ScenarioIdNo"];

        /// <summary>
        /// 访问地址
        /// </summary>
        public static string AIGC_ServiceUrl= ConfigurationManager.AppSettings["AIGC_ServiceUrl"];
    }
}