using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.AppStore.ClientApp.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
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
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_LoginOut = ConfigurationManager.AppSettings["SiteDomain_Passport"] + "LoginOut";

        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// AppstoreService
        /// </summary>
        public static string SiteDomain_AppstoreService = ConfigurationManager.AppSettings["SiteDomain_AppstoreService"];

        /// <summary>
        /// 开发平台地址
        /// </summary>
        public static string OpenPlatformUrl = ConfigurationManager.AppSettings["OpenPlatformUrl"];

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];
    }
}
