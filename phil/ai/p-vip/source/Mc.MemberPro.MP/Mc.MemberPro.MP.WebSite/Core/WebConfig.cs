using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.MP.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.MemberPro.MP.WebSite.Core
{
    /// <summary>
    /// 站点配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置
        public static readonly string SystemID = "Memberplus_MP";
        public static readonly string SystemName = "付费会员MP";
        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetSection("Tracing").GetValue<string>("Environment"));

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Sevice_UserCenter = ConfigurationManager.AppSettings[nameof(Sevice_UserCenter)];

        /// <summary>
        /// 付费会员service
        /// </summary>
        public static string Service_VIP = ConfigurationManager.AppSettings[nameof(Service_VIP)];

        /// <summary>
        /// 服务市场接口
        /// </summary>
        public static string Service_AppStore = ConfigurationManager.AppSettings[nameof(Service_AppStore)];

        /// <summary>
        /// 服务市场
        /// </summary>
        public static string Site_Plugin = ConfigurationManager.AppSettings[nameof(Site_Plugin)];

        /// <summary>
        ///  付费会员模块在服务市场中的插件编号
        /// </summary>
        public static string PluginNo = ConfigurationManager.AppSettings[nameof(PluginNo)];

        #endregion

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain = ConfigurationManager.AppSettings[nameof(SiteDomain)];

        /// <summary>
        /// 每次导出数据到Excel的数量限制
        /// </summary>
        public static int Export_MaxCount = ServiceConfig.Export_MaxCount = int.Parse(ConfigurationManager.AppSettings[nameof(Export_MaxCount)]);

        /// <summary>
        /// 总共导出数据到Excel的数量限制
        /// </summary>
        public static int Export_AllMaxCount = ServiceConfig.Export_AllMaxCount = int.Parse(ConfigurationManager.AppSettings[nameof(Export_AllMaxCount)]);

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];

        /// <summary>
        /// 单点登录地址
        /// </summary>
        public static string Site_Passport = ConfigurationManager.AppSettings[nameof(Site_Passport)];

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];

        /// <summary>
        /// 授权中心（无权限提示地址）
        /// </summary>
        public static string Site_PMSN_NoPermissionUrl
        {
            get {
                return Site_PMSN + "other/PermissionError?callbackUrl=";
            }
            private set { }
        }

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

        /// <summary>
        /// 文件上传基础路径
        /// </summary>        
        public static string Site_Upload = ServiceConfig.Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];


        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = ConfigurationManager.AppSettings[nameof(Site_Config)];

        /// <summary>
        /// 下载中心
        /// </summary>
        public static string Site_MP = ConfigurationManager.AppSettings[nameof(Site_MP)];

        /// <summary>
        /// 标准版商场基础信息服务地址
        /// </summary>
        public static string Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 文件服务器的目录Key
        /// </summary>
        public static string UploadBaseKey = ServiceConfig.UploadBaseKey = ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 新版Layout地址
        /// </summary>        
        public static string Site_Res = ConfigurationManager.AppSettings[nameof(Site_Res)];

        /// <summary>
        /// 新版Layout地址
        /// </summary>        
        public static string Site_MpRes = ConfigurationManager.AppSettings[nameof(Site_MpRes)];

        /// <summary>
        /// 销控
        /// </summary>
        public static string PMS_Service = ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 券中心service
        /// </summary>
        public static string Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];

        /// <summary>
        /// 会员权益VUE站点
        /// </summary>
        public static string MemberRightSiteUrl = ConfigurationManager.AppSettings[nameof(MemberRightSiteUrl)];

        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Park_Discount = ConfigurationManager.AppSettings[nameof(Park_Discount)];
    }
}