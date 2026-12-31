using Mallcoo.AspNetCore;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.MP.WebSite.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID = ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static readonly string SystemName = ConfigurationManager.AppSettings["Tracing:SystemName"];

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 导出时间间隔
        /// </summary>
        public static string Export_Minute = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Export_Minute"];

        #endregion

        #region 配置系统替换值

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain { get; set; }

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth { get; set; }

        /// <summary>
        /// 单点登录地址
        /// </summary>
        public static string Site_Passport { get; set; }

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN { get; set; }

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath { get; set; }

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 { get; set; }

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config { get; set; }

        /// <summary>
        /// 标准版API
        /// </summary>
        public static string API_Home10 { get; set; }

        /// <summary>
        /// 卡券系统后台站点地址
        /// </summary>
        public static string Site_Coupon { get; set; }

        /// <summary>
        /// 卡券系统接口服务2.0
        /// </summary>
        public static string Service_Coupon2 { get; set; }

        /// <summary>
        /// 标准版商场基础信息服务
        /// </summary>
        public static string Service_Mall = string.Empty;

        /// <summary>
        /// 标准版后台
        /// </summary>
        public static string Site_MP = string.Empty;

        #endregion

        #region 本站特有值

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;

        /// <summary>
        /// 图片上传基础路径
        /// </summary>
        public static string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 资源站点地址
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 应用密钥重置后过期时间(分钟)
        /// </summary>
        public static int APPKeyExpireTime = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["APPKeyExpireTime"]);

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// <summary>
        /// PMSN 站点地址
        /// </summary>
        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// Passport站点地址
        /// </summary>
        public static string SiteDomain_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// tracingkafka链接地址
        /// </summary>
        public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];


        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string MPAuth_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MPAuth_Service"];
        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            SiteDomain = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain)];
            ConfigItem.Add("Site_MP_Open", SiteDomain);

            Service_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
            ConfigItem.Add(nameof(Service_MPAuth), Service_MPAuth);

            Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];
            ConfigItem.Add(nameof(Service_Mall), Service_Mall);

            Site_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Passport)];
            ConfigItem.Add(nameof(Site_Passport), Site_Passport);

            Site_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_PMSN)];
            ConfigItem.Add(nameof(Site_PMSN), Site_PMSN);

            Site_JSBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];
            ConfigItem.Add(nameof(Site_JSBasePath), Site_JSBasePath);

            Site_i1 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_i1)];
            ConfigItem.Add(nameof(Site_i1), Site_i1);

            Site_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Config)];
            ConfigItem.Add(nameof(Site_Config), Site_Config);

            API_Home10 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(API_Home10)];
            ConfigItem.Add(nameof(API_Home10), API_Home10);

            Site_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon)];
            ConfigItem.Add(nameof(Site_Coupon), Site_Coupon);

            Service_Coupon2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon2)];
            ConfigItem.Add(nameof(Service_Coupon2), Service_Coupon2);

            Site_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_MP)];
            ConfigItem.Add(nameof(Site_MP), Site_MP);

            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);


            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion

        #region 返回首页

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }
            var HttpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            HttpContext.Response.Redirect(string.Format("/error/index?msg={0}", HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
        }
        #endregion

        /// <summary>
        /// 正式环境统一错误页
        /// </summary>
        public static void Goto500Error()
        {
                var HttpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
                HttpContext.Response.Redirect(WebConfig.SiteDomain_MP + "/error.html");
        }
    }
}