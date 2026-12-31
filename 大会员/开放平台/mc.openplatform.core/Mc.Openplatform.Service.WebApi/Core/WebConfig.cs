using Mallcoo.AspNetCore;
using Mc.OpenPlatform.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;

namespace Mc.OpenPlatform.Service.WebApi.Core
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
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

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
                    environmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }

        #endregion

        #region 本站配置

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static readonly string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"].Trim();

        #endregion

        #region 配置系统配置值

        /// <summary>
        /// 图片服务器地址
        /// </summary>
        public static string Site_i1 = string.Empty;

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = string.Empty;

        public static string Service_Coupon2 = string.Empty;

        /// 标准版商场ClientMallService的Api基本路径
        /// </summary>
        public static string Service_Mall = string.Empty;


        #endregion

        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            //不从config中去取，全部从配置中取
            //    if (data.Code == Config.Code.Code.Success)
            //    {
            //        ConfigItem = data.Data;
            //        Site_i1 = ConfigItem.ContainsKey(nameof(Site_i1)) ? ConfigItem[nameof(Site_i1)] : string.Empty;
            //        Service_User = ConfigItem.ContainsKey(nameof(Service_User)) ? ConfigItem[nameof(Service_User)] : string.Empty;
            //        Service_Coupon2 = ConfigItem.ContainsKey(nameof(Service_Coupon2)) ? ConfigItem[nameof(Service_Coupon2)] : ConfigurationManager.AppSettings["Service_Coupon2"].Trim();
            //        Service_Mall = ConfigItem.ContainsKey(nameof(Service_Mall)) ? ConfigItem[nameof(Service_Mall)] : string.Empty;
            //    }
            //}

            ////设置本地数据
            //if (EnvironmentType == 10 && ConfigItem.Count == 0)
            //{
            //    ConfigItem.Add(nameof(Site_i1), ConfigurationManager.AppSettings[nameof(Site_i1)]);
            //    Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

            //    ConfigItem.Add(nameof(Service_User), ConfigurationManager.AppSettings[nameof(Service_User)]);
            //    Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

            //    ConfigItem.Add(nameof(Service_Coupon2), ConfigurationManager.AppSettings[nameof(Service_Coupon2)]);
            //    Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

            //    ConfigItem.Add(nameof(Service_Mall), ConfigurationManager.AppSettings[nameof(Service_Mall)]);
            //    Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];
                
            //    ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);
            //    ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            //    ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            //}


            ConfigItem.Add(nameof(Site_i1), ConfigurationManager.AppSettings[nameof(Site_i1)]);
            Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

            ConfigItem.Add(nameof(Service_User), ConfigurationManager.AppSettings[nameof(Service_User)]);
            Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

            ConfigItem.Add(nameof(Service_Coupon2), ConfigurationManager.AppSettings[nameof(Service_Coupon2)]);
            Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

            ConfigItem.Add(nameof(Service_Mall), ConfigurationManager.AppSettings[nameof(Service_Mall)]);
            Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
