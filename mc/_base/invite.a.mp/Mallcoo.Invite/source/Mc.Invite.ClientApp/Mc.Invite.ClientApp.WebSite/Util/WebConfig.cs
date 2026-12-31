using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "Custom_WebApp";
        public static readonly string SystemName = "定制WebApp";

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
        public static readonly string RootUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["RootUrl"]);

        /// <summary>
        /// 当前站点api
        /// </summary>
        public static string SiteDomain_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_API"]);

        /// <summary>
        /// 当前站点
        /// </summary>
        public static string SiteDomain_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_WebSite"]);

        /// <summary>
        /// 标准版api
        /// </summary>
        public static string SiteDomain_Home_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Home_API"]);
        /// 地图站点
        /// </summary>
        public static string MapWebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["MapWebSite"]);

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
        public static string SiteDomain_UserCenter_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_UserCenter"]);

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
        public readonly static string CookieCommonDomain = ConfigurationManager.AppSettings["CookieCommonDomain"];

        /// <summary>
        /// API站点域名
        /// </summary>
        public readonly static string ApiSiteUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["ApiUrl"]);

        /// <summary>
        /// lapp站点域名
        /// </summary>
        public readonly static string LappUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["LappUrl"]);

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string Environment = ConfigurationManager.AppSettings["Environment"];

        /// <summary>
        /// 环境
        /// </summary>
        public readonly static string MUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["MUrl"]);

        /// <summary>
        /// cookie 时间
        /// </summary>
        public readonly static double CookieExpiresDays = 30;

        /// <summary>
        /// 卡券域名
        /// </summary>
        public readonly static string SiteDomain_Coupon = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Coupon"]);
        /// <summary>
        /// 换礼域名
        /// </summary>
        public readonly static string SiteDomain_Gift = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Gift"]);
        /// <summary>
        /// 换礼域名API
        /// </summary>
        public readonly static string SiteDomain_Gift_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Gift_API"]);
        /// <summary>
        /// 团购域名
        /// </summary>
        public readonly static string SiteDomain_Tuan = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Tuan"]);
        /// <summary>
        /// 团购域名API
        /// </summary>
        public readonly static string SiteDomain_Tuan_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Tuan_API"]);
        /// <summary>
        /// 优惠活动域名API
        /// </summary>
        public readonly static string SiteDomain_Hui_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Hui_API"]);
        /// <summary>
        /// 优惠活动域名
        /// </summary>
        public readonly static string SiteDomain_Hui_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Hui_WebSite"]);

        /// <summary>
        /// 车场域名
        /// </summary>
        public readonly static string SiteDomain_Park = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Park"]);
        public readonly static string SiteDomain_Parking = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Parking"]);

        /// <summary>
        /// 车场接口
        /// </summary>
        public readonly static string SiteDomain_Park_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Park_API"]);
        /// <summary>
        /// 支付中心
        /// </summary>
        public readonly static string SiteDomain_PayCenter = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_PayCenter"]);


        /// <summary>
        /// 内容管理服务地址
        /// </summary>
        public readonly static string ContentServiceUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["ContentService"]);

        public readonly static string SiteDomain_Content = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Content"]);

        /// <summary>
        /// 游戏地址
        /// </summary>
        public readonly static string SiteDomain_Game = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Game"]);


        /// <summary>
        /// BI地址
        /// </summary>
        public readonly static string SiteDomain_BI_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_BI_WebSite"]);

        /// <summary>
        /// 付费会员地址
        /// </summary>
        public readonly static string SiteDomain_VIP_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_VIP_WebSite"]);

        /// <summary>
        /// 前端地图地址
        /// </summary>
        public readonly static string SiteDomain_MapWebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_MapWebSite"]);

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
