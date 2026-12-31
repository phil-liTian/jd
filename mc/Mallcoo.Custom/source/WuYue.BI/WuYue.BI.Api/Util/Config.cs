using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace WuYue.BI.Api.Util
{
    public static class Config
    {
        public const string SystemID = "WuYue.BI.Api";
        public const string SystemName = "吾悦BI站点API";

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

        public static string ApiSiteUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["ApiSiteUrl"];
            }
        }

        public static string TracingLogKafkaBroker
        {
            get
            {
                return ConfigurationManager.AppSettings["TracingLogKafkaBroker"];
            }
        }

        public static string SiteDomain_Park_API
        {
            get
            {
                return ConfigurationManager.AppSettings["SiteDomain_Park_API"];
            }
        }

        public static string SiteDomain_CMSAuthService
        {
            get
            {
                return ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
            }
        }

        public static string MallService
        {
            get
            {
                return ConfigurationManager.AppSettings["MallService"];
            }
        }

        public static string BI_API
        {
            get
            {
                return ConfigurationManager.AppSettings["BI_API"];
            }
        }

        private static long _BI_ProjectID = 0;
        public static long BI_ProjectID
        {
            get
            {
                if (_BI_ProjectID == 0)
                {
                    if (!long.TryParse(ConfigurationManager.AppSettings["BI_ProjectID"], out _BI_ProjectID))
                    {
                        _BI_ProjectID = 401;
                    }
                }
                return _BI_ProjectID;

            }
        }

        /// <summary>
        /// OSS上传地址
        /// </summary>
        public static string UploadUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["UploadUrl"];
            }
        }
    }
}