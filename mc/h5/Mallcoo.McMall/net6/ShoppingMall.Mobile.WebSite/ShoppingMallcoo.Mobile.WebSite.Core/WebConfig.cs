using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core
{
    public static class WebConfig
    {
        public static readonly string SystemID = "Point_Shopping";
        public static readonly string SystemName = "电商_积分商城WebApp";


        public static string SiteDomain = ConfigurationManager.AppSettings["SiteDomain"];

        /// <summary>
        /// 标准版 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string SiteDomain_ClientUser_Service = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"]);

        /// <summary>
        /// 登录站点url地址(lapp api)
        /// </summary>
        public static string SiteDomain_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_API"]);

        /// <summary>
        /// 电商前端API地址
        /// </summary>
        public static string SiteDomain_ClientAppService = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_ClientAppService"]);
        
        /// <summary>
        /// 登录Url
        /// </summary>
        public static string LoginUrl = BasicWebConfig.SiteDomain_Lapp + "User/AcceptToken";

        /// <summary>
        /// Lapp登录检查地址
        /// </summary>
        public static string SiteDomain_LappCheckLoin = BasicWebConfig.SiteDomain_Lapp + "user/InitAuthInfo";

        /// <summary>
        /// 地图WebSite
        /// </summary>
        public static string SiteDomain_Map = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Map"]);

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["DynamicImagePath"]);

        /// <summary>
        /// OPService
        /// </summary>
        public static readonly string OpServiceUrl = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["OpService"]);
        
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

        /// <summary>
        /// Lapp存储token的cookie名字
        /// </summary>
        public static string CookieName = ConfigurationManager.AppSettings["CookieName"];

        /// <summary>
        /// 支付中心（去支付地址）
        /// </summary>
        public static string GoPay = ConfigurationManager.AppSettings["GoPay"];

        /// <summary>
        /// 埋点JS
        /// </summary>
        public static string MchmSrc = ConfigurationManager.AppSettings["MchmSrc"];

        /// <summary>
        /// 积分展示名称
        /// </summary>
        public static string JFName
        {
            get
            {
                string name = "积分";
                //良食局返回“良票”，否则返回积分
                if (Util.MallHelper.IsLSJ(BasicWebConfig.EnvironmentType, HttpContextData.MallID))
                {
                    name = "良票";
                }
                return name;
            }
        }

        /// <summary>
        /// Kafka
        /// </summary>
        public static string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
    }
}
