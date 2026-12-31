using Mc.Config.Service.Client;
using Mc.Promotion.BaseRepository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.WebAPP.API.HostCore.Util
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "Hui_WebApp_API";
        public static readonly string SystemName = "商场活动优惠应用API";

        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        /// <summary>
        /// 卡券系统接口服务
        /// </summary>
        public static string Service_Coupon = string.Empty;

        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = string.Empty;

        /// <summary>
        /// 标准版商场基础信息服务 
        /// </summary>
        public static string Service_Mall = string.Empty;

        /// <summary>
        /// 消息中心 
        /// </summary>
        public static string Service_MessageCenter = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            if (EnvironmentType != 10)
            {
                //初始化配置系统客户端
                Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(WebConfig.Service_Config));
                //配置文件存储路径
                var configPath = "D:\\SystemConfig\\hui.api10.mallcoo.cn";
                //创建文件夹
                Mc.Web.Util.FileHelper.CreateAFolder(configPath);
                //设置配置文件地址
                Mc.Config.Service.Client.ConfigAPIClient.FileAddress = configPath + "\\config.json";

                //获取配置信息
                var data = ConfigAPIClient.GetInstance.GetByType(new Mc.Config.ContractModel.DTO.Config.GetByTypeParam() { type = (Mc.Config.Enum.SettingType)EnvironmentType });
                if (data.Code == Mc.Config.Code.Code.Success)
                {
                    ConfigItem = data.Data;

                    #region 非DB配置走本地webconfig配置
                    Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];
                    Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
                    Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];
                    Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
                    #endregion
                }
            }

            //设置本地数据
            if (EnvironmentType == 10 && ConfigItem.Count == 0)
            {
                ConfigItem.Add(nameof(Service_Coupon), ConfigurationManager.AppSettings[nameof(Service_Coupon)]);
                Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];

                ConfigItem.Add(nameof(Service_User), ConfigurationManager.AppSettings[nameof(Service_User)]);
                Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
                
                ConfigItem.Add(nameof(Service_OPService), ConfigurationManager.AppSettings[nameof(Service_OPService)]);
                Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

                ConfigItem.Add(nameof(Service_Mall), ConfigurationManager.AppSettings[nameof(Service_Mall)]);
                Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

                ConfigItem.Add(nameof(Service_MessageCenter), ConfigurationManager.AppSettings[nameof(Service_MessageCenter)]);
                Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)].ConnectionString);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_PP_Mallcoo), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_PP_Mallcoo)].ConnectionString);
            }
            DBConfigHelp.Init(ConfigItem);
        }
    }
}
