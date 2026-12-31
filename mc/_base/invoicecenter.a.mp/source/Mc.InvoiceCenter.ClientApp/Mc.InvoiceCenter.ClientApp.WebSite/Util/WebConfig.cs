using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "InvoiceCenter_WebApp";
        public static readonly string SystemName = "发票中心WebApp";

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_invoicecenter";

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
        /// 当前站点api
        /// </summary>
        public static string SiteDomain_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_API"]);

        /// <summary>
        /// 当前站点
        /// </summary>
        public static string SiteDomain_WebSite = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_WebSite"]);
    }
}