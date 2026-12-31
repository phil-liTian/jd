using Mc.OpenPlatform.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Core
{
    /// <summary>
    /// 配置信息
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static readonly string SystemName =  Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        private static int? environmentType;

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType
        {
            get
            {
                if (!environmentType.HasValue)
                {
                    environmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        /// <summary>
        /// 日志追踪ID(第一次新增日志的主键ID)
        /// </summary>
        public static readonly string Mc_LogTraceID = string.Empty;

        /// <summary>
        /// kafka地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #endregion

        #region 本站特有配置

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 标准版Lapp存储token的cookie名字
        /// </summary>
        public static string Cookie_MP_Lapp_TokenName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Cookie_MP_Lapp_TokenName)].Trim();

        /// <summary>
        /// 标准版Lapp存储token的cookie名字
        /// </summary>
        public static string Cookie_MP_Lapp_UserID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Cookie_MP_Lapp_UserID)].Trim();

        /// <summary>
        /// 标准版Lapp存储token的OpenID名字
        /// </summary>
        public static string Cookie_MP_Lapp_OpenID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Cookie_MP_Lapp_OpenID)].Trim();

        /// <summary>
        /// 标准版Lapp存储token的MallID名字
        /// </summary>
        public static string Cookie_MP_Lapp_MallID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Cookie_MP_Lapp_MallID)].Trim();

        /// <summary>
        /// 标准版Cookie的域
        /// </summary>
        public static string Domain_MP_Lapp = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Domain_MP_Lapp)].Trim();

        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// 标准版C端开放平台授权登录站点地址
        /// </summary>
        public static string Site_MP_OAuth = string.Empty;

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// 标准版用户中心
        /// </summary>
        public static string Site_MP_UserCenter = string.Empty;

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = string.Empty;

        /// <summary>
        /// 标准版商场基础信息服务
        /// </summary>
        public static string Service_Mall = string.Empty;

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            //本地配置（不再依赖配置中心）
            Site_MP_OAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_MP_OAuth)];
            ConfigItem.Add(nameof(Site_MP_OAuth), Site_MP_OAuth);

            Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];
            ConfigItem.Add(nameof(Service_User), Service_User);

            Site_MP_UserCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_MP_UserCenter)];
            ConfigItem.Add(nameof(Site_MP_UserCenter), Site_MP_UserCenter);

            Site_JSBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];
            ConfigItem.Add(nameof(Site_JSBasePath), Site_JSBasePath);

            Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];
            ConfigItem.Add(nameof(Service_Mall), Service_Mall);

            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log)]);

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        } 

        #endregion
    }
}