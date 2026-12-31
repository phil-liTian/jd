using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Core
{
    public static class WebConfig
    {
        public static readonly string SystemID = "MPUserIdentity.PmsnManager";
        public static readonly string SystemName = "MP权限管理系统";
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
        /// 配置环境
        /// </summary>
        public static string EnvironmentStr
        {
            get
            {
                switch (EnvironmentType)
                {
                    case "0":
                        return "-t";
                    case "1":
                        return "-p";
                    default:
                        return string.Empty;
                }
            }
        }
        /// <summary>
        /// CMS服务
        /// </summary>
        //public static readonly string SiteDomain_CMSService = ConfigurationManager.AppSettings["SiteDomain_CMSService"].ToString();

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static readonly string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
        
        /// <summary>
        /// CMS登录
        /// </summary>
        public static readonly string SiteDomain_CMSAuthWebSite = ConfigurationManager.AppSettings["SiteDomain_CMSAuthWebSite"];

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static readonly string JSBasePath = System.Configuration.ConfigurationManager.AppSettings["JSBasePath"];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static readonly string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadBasePath"];

        /// <summary>
        /// OSS基础路径
        /// </summary>        
        public static readonly string OssBaseUrl = System.Configuration.ConfigurationManager.AppSettings["OssBaseUrl"];
        
        /// <summary>
        /// 当前站点url地址
        /// </summary>
        public static readonly string SiteDomain = ConfigurationManager.AppSettings["SiteDomain"];

        /// <summary>
        /// 商场ID
        /// </summary>
        public static readonly long CodeMallID =Convert.ToInt64(ConfigurationManager.AppSettings["CodeMallID"]);

        /// <summary>
        /// OPService
        /// </summary>
        public static readonly string Service_OPService = ConfigurationManager.AppSettings["Service_OPService"];

        /// <summary>
        /// OPenService
        /// </summary>
        public static readonly string Service_OPenService = ConfigurationManager.AppSettings["Service_OPenService"];

        /// <summary>
        /// 用户登录地址
        /// </summary>
        public static readonly string LoginUrl = ConfigurationManager.AppSettings["SiteDomain_CMSAuthWebSite"].ToString() + "Login";

        /// <summary>
        /// 第三方认证接口地址
        /// </summary>
        public static readonly string Service_IAuth = ConfigurationManager.AppSettings["InnerAuthAPI"];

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
        /// 抽奖站点地址
        /// </summary>
        public static readonly string SiteDomain_Lottery = ConfigurationManager.AppSettings["SiteDomain_Lottery"].Trim();

        /// <summary>
        /// 标准版CMS站点地址
        /// </summary>
        public static readonly string SiteDomain_CMS_BZB = ConfigurationManager.AppSettings["SiteDomain_CMS_BZB"].Trim();

        /// <summary>
        /// 项目版CMS站点地址
        /// </summary>
        public static readonly string SiteDomain_CMS_XMB = ConfigurationManager.AppSettings["SiteDomain_CMS_XMB"].Trim();

        /// <summary>
        /// 电商CMS站点地址
        /// </summary>
        public static readonly string SiteDomain_CMS_Shopping = ConfigurationManager.AppSettings["SiteDomain_CMS_Shopping"].Trim();

        /// <summary>
        /// POS盒子后台管理站点地址
        /// </summary>
        public static readonly string SiteDomain_PosBox = ConfigurationManager.AppSettings["SiteDomain_PosBox"].Trim();

        /// <summary>
        /// CRM后台站点地址
        /// </summary>
        public static readonly string SiteDomain_CRM = ConfigurationManager.AppSettings["SiteDomain_CRM"].Trim();

        /// <summary>
        /// 卡券系统后台站点
        /// </summary>
        public static readonly string SiteDomain_Voucher = ConfigurationManager.AppSettings["SiteDomain_Voucher"].Trim();
        
        /// <summary>
        /// 车场系统后台站点
        /// </summary>
        public static readonly string SiteDomain_Park = ConfigurationManager.AppSettings["SiteDomain_Park"].Trim();
         /// <summary>
        /// 影院系统后台站点
        /// </summary>
        public static readonly string SiteDomain_Movie = ConfigurationManager.AppSettings["SiteDomain_Movie"].Trim();        

        /// <summary>
        /// 菜单读取开关，True 读取XML，False 读取Mongodb
        /// </summary>
        public static readonly bool MenuSource = Convert.ToBoolean(ConfigurationManager.AppSettings["MenuSource"].Trim());

        /// <summary>
        /// 域名读取开关，True 读取webconfig，False 读取Mongodb
        /// </summary>
        public static readonly bool DomainSource = Convert.ToBoolean(ConfigurationManager.AppSettings["DomainSource"].Trim());
        
        /// <summary>
        /// Mp后台
        /// </summary>
        public static readonly string SiteDomain_Mp = ConfigurationManager.AppSettings["SiteDomain_Mp"].Trim();

        /// <summary>
        /// tracingkafka链接地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings["TracingLogKafkaBroker"].Trim();
        
    }

}