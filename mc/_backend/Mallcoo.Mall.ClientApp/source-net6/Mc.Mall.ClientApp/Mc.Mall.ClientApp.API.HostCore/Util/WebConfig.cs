//using Mc.Config.Service.Client;
using Mc.Mall.ClientApp.BaseRepository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Util
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public static class WebConfig
    {
        public static readonly string SystemID = "Mall_ClientApp_API";
        public static readonly string SystemName = "商场客户端应用API";

        /// <summary>
        /// 数据加密Key
        /// </summary>
        public static readonly string PwdKey = "y.@3f%*x";

        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public static readonly int CouponVerdueCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CouponVerdueCount"]);

        /// <summary>
        /// 卡券系统接口服务 2.0
        /// </summary>
        public static string Service_Coupon_v2 = string.Empty;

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
        /// 项目版api 
        /// </summary>
        public static string Api_Project = string.Empty;
        /// <summary>
        /// mpService 
        /// </summary>
        public static string Service_MP = string.Empty;


        /// <summary>
        /// 消息中心 
        /// </summary>
        public static string Service_MessageCenter = string.Empty;

        /// <summary>
        /// 标准版Home
        /// </summary>
        public static string Site_MP_Home = string.Empty;

        /// <summary>
        /// 付费会员接口服务
        /// </summary>
        public static string Service_MemberPro = string.Empty;

        /// <summary>
        /// 抽奖Service
        /// </summary>
        public static string Service_Lottery = string.Empty;

        /// <summary>
        ///新版抽奖
        /// </summary>
        public static string Service_Fun = string.Empty;
        /// <summary>
        /// MallcooPay
        /// </summary>
        public static string MallcooPayUrl = string.Empty;
        /// <summary>
        /// MongoDB_MP_Config
        /// </summary>
        public static string MongoDB_MP_Config = string.Empty;

        public static long MGJDefault_MallID {
            get {
                try
                {
                    return Convert.ToInt64(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MGJDefault_MallID"]);
                }
                catch (Exception)
                {
                    //默认返回10000
                    return 10000;
                }
            } 
        }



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
                //设置配置文件地址
                Mc.Config.Service.Client.ConfigAPIClient.FileAddress = "home-api-config.json";

                //获取配置信息
                var data = Mc.Config.Service.Client.ConfigAPIClient.GetInstance.GetByType(new Mc.Config.ContractModel.DTO.Config.GetByTypeParam() { type = (Mc.Config.Enum.SettingType)EnvironmentType });
                if (data.Code == Mc.Config.Code.Code.Success)
                {
                    ConfigItem = data.Data;

                    #region 非DB配置走本地webconfig配置
                    Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];
                    Service_Lottery = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Lottery)];
                    Service_Fun = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Fun)];
                    MallcooPayUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(MallcooPayUrl)];


                    Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];
                    Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];
                    Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];
                    Api_Project = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)];
                    Service_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MP)];
                    Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
                    #endregion

                    Site_MP_Home = ConfigItem.ContainsKey(nameof(Site_MP_Home)) ? ConfigItem[nameof(Site_MP_Home)] : string.Empty;
                    Service_MemberPro = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MemberPro)];

                    #region ConfigDB配置走本地webconfig配置
                    DBConfigHelp.MongoDB_MP_Config=Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_Config) + ":ConnectionString"];
                    DBConfigHelp.MongoDB_MP_SP_Mall= Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall) + ":ConnectionString"];
                    DBConfigHelp.MongoDB_MP_SP_UserCenter=Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter) + ":ConnectionString"];

                    #endregion
                }
            }
            //设置本地数据
            if (EnvironmentType == 10 && ConfigItem.Count == 0)
            {
                ConfigItem.Add(nameof(Service_Coupon_v2), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)]);
                Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];

                ConfigItem.Add(nameof(Service_Lottery), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Lottery)]);
                Service_Lottery = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Lottery)];


                ConfigItem.Add(nameof(Service_Fun), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Fun)]);
                Service_Fun = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Fun)];

                ConfigItem.Add(nameof(MallcooPayUrl), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(MallcooPayUrl)]);
                MallcooPayUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(MallcooPayUrl)];

                ConfigItem.Add(nameof(Service_User), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)]);
                Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];

                ConfigItem.Add(nameof(Service_OPService), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)]);
                Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];

                ConfigItem.Add(nameof(Service_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)]);
                Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];

                ConfigItem.Add(nameof(Api_Project), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)]);
                Api_Project = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)];

                ConfigItem.Add(nameof(Service_MP), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MP)]);
                Service_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MP)];

                ConfigItem.Add(nameof(Service_MessageCenter), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)]);
                Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_Config), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_Config) + ":ConnectionString"]);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall) + ":ConnectionString"]);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter) + ":ConnectionString"]);

                ConfigItem.Add(nameof(Service_MemberPro), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MemberPro)]);
                Service_MemberPro = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MemberPro)];

                #region ConfigDB配置走本地webconfig配置
                DBConfigHelp.MongoDB_MP_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_Config) + ":ConnectionString"];
                DBConfigHelp.MongoDB_MP_SP_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall) + ":ConnectionString"];
                DBConfigHelp.MongoDB_MP_SP_UserCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter) + ":ConnectionString"];

                #endregion
            }

            DBConfigHelp.Init(ConfigItem);
        }
    }
}
