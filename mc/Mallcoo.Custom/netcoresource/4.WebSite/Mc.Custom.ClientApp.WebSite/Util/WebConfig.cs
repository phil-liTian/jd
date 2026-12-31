using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Custom.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Custom_WebApp";
        public static readonly string SystemName = "定制相关WebApp";

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_custom";

        /// <summary>
        /// 是否为生产环境
        /// </summary>
        /// <returns></returns>
        public static bool IsProductionSettingEnvironment()
        {
            return string.Equals(EnvironmentType, "Production", StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// 根路径
        /// </summary>
        public static readonly string RootUrl = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RootUrl"]);

        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CustomAPI"]);

        /// <summary>
        /// 标准版
        /// </summary>
        public static string SiteDomain_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_WebSite"]);
        
        public static string SiteDomain_Host = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Host"]);
        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_Home_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Home_API"]);
        /// 地图站点
        /// </summary>
        public static string MapWebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["MapWebSite"]);

        /// <summary>
        /// 支付中心
        /// </summary>
        public static string SiteDomain_PayCenter = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_PayCenter"]);

        /// <summary>
        /// 车场API
        /// </summary>
        public static string SiteDomain_Park_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Park_API"]);

        /// <summary>
        /// 车场C端
        /// </summary>
        public static string SiteDomain_Park = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Park"]);


        /// <summary>
        /// 券中心
        /// </summary>
        public static string SiteDomain_CouponCenter = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_CouponCenter"]);

        public static string SiteDomain_WebSite_NoSlash
        {
            get
            {
                var siteUrlLast = SiteDomain_WebSite.Substring(SiteDomain_WebSite.Length - 1);
                if (siteUrlLast.IndexOf("/") > -1)
                {
                    return SiteDomain_WebSite.Substring(0, SiteDomain_WebSite.Length - 1);
                }
                return SiteDomain_WebSite;
            }
        }

        /// <summary>
        /// 用户中心web
        /// </summary>
        public static string SiteDomain_UserCenter_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_UserCenter_WebSite"]);

        /// <summary>
        /// 公共静态资源库
        /// </summary>
        public static string SiteDomain_Res = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Res"]);

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["DynamicImagePath"]);

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string DynamicImgFolder = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["DynamicImgFolder"]);

        /// <summary>
        /// 默认图片（头像）地址
        /// </summary>
        public static string DynamicDefaultSrc = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["DynamicDefaultSrc"]);

        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public static readonly string UploadBasePath = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["UploadBasePath"]);

        /// <summary>
        /// 通用cookie域
        /// </summary>
        public readonly static string CookieCommonDomain = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["CookieCommonDomain"]);

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string Environment = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["Environment"]);

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string MUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["MUrl"]);


        public readonly static string SiteDomain_Home_API_Outer = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Home_API_Outer"]);

        /// <summary>
        /// cookie 时间
        /// </summary>
        public readonly static double CookieExpiresDays = 30;

        #region 是否资源压缩
        private static bool? isAssetsCompress = null;
        /// <summary>
        /// 是否资源压缩
        /// </summary>
        public static bool IsAssetsCompress
        {
            get
            {
                if (!isAssetsCompress.HasValue)
                {
                    try
                    {
                        isAssetsCompress = bool.Parse(ConfigurationManager.AppSettings["IsAssetsCompress"]);
                    }
                    catch
                    {
                        isAssetsCompress = false;
                    }
                }

                return isAssetsCompress.Value;
            }
        }
        #endregion


    }
}
