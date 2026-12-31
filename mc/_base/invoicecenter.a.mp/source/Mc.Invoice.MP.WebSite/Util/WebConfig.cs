using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static int AppID = 4;//项目版项目层

        /// <summary>
        /// 
        /// </summary>
        public static string SiteDomain_Upload3 = ConfigurationManager.AppSettings["UploadBasePath"];

        /// <summary>
        /// 
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];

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
        /// CRM地址
        /// </summary>
        [Obsolete]
        public static string SiteDomain_ClientUserMP = ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];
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
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"];

        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// 基础信息站点
        /// </summary>
        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// cacheDb
        /// </summary>
        public static string Cache_InvoiceCenter_DB = ConfigurationManager.AppSettings["Cache_InvoiceCenter_DB"] ?? "0";

        /// <summary>
        /// 定制站点服务
        /// </summary>
        public static string CustomService = ConfigurationManager.AppSettings["CustomService"];

        public static string MonthlyCar = ConfigurationManager.AppSettings["MonthlyCar"];
    }
}