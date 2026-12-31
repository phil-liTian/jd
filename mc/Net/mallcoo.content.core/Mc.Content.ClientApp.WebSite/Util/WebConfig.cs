using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.AspNetCore;

namespace Mc.Content.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Content_WebApp";
        public static readonly string SystemName = "内容WebApp";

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
        public const string WebSiteKey = "wsk_content";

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
        public static readonly string RootUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RootUrl"];

        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ContentAPI"];

        /// <summary>
        /// 标准版
        /// </summary>
        public static string SiteDomain_WebSite = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_WebSite"];

        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_Home_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Home_API"];
        /// 地图站点
        /// </summary>
        public static string MapWebSite = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MapWebSite"];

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
        public static string SiteDomain_UserCenter_WebSite = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_UserCenter_WebSite"];

        /// <summary>
        /// 公共静态资源库
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string DynamicImgFolder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 默认图片（头像）地址
        /// </summary>
        public static string DynamicDefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public static readonly string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];

        /// <summary>
        /// 通用cookie域
        /// </summary>
        public readonly static string CookieCommonDomain = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CookieCommonDomain"];

        /// <summary>
        /// API站点域名
        /// </summary>
        public readonly static string ApiSiteUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ApiUrl"];

        /// <summary>
        /// lapp站点域名
        /// </summary>
        public readonly static string LappUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LappUrl"];

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string Environment = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Environment"];

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string MUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MUrl"];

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
                        isAssetsCompress = bool.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IsAssetsCompress"]);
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
        /// <summary>
        /// 小程序地址
        /// </summary>
        public static string _liteapp_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LiteApp_Site"];
        public static string SiteDomain_LiteApp
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_liteapp_Url))
                {
                    _liteapp_Url = DoaminFormat("https://m{env}.mallcoo.cn/a/passport/");
                }
                return _liteapp_Url;
            }
        }
        private static string DoaminFormat(string domain)
        {
            if (string.IsNullOrEmpty(domain))
            {
                return domain;
            }
            string placeholder = null;
            switch (EnvironmentType)
            {
                case "1":
                    placeholder = "-p";
                    break;
                case "2":
                    placeholder = "";
                    break;
                default:
                    placeholder = "-t";
                    break;
            }


            return domain.Replace("{env}", placeholder);
        }

    }
}
