using Mc.Config.Service.Client;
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
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public static readonly int CouponVerdueCount = Convert.ToInt32(ConfigurationManager.AppSettings["CouponVerdueCount"]);

        ///// <summary>
        ///// 标准版LAPP
        ///// </summary>
        //public static string Site_MP_Home = string.Empty;

        /// <summary>
        /// 卡券系统接口服务
        /// </summary>
        public static string Service_Coupon = string.Empty;

        /// <summary>
        /// 卡券系统接口服务 2.0
        /// </summary>
        public static string Service_Coupon_v2 = string.Empty;

        /// <summary>
        /// 集团券
        /// </summary>
        public static string Couponthird_Service = string.Empty;
        


        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User = string.Empty;

        ///// <summary>
        ///// 标准版用户中心
        ///// </summary>
        //public static string Site_MP_UserCenter = string.Empty;

        ///// <summary>
        ///// C端停车场
        ///// </summary>
        //public static string Site_Park = string.Empty;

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
        /// MallcooPay
        /// </summary>
        public static string MallcooPayUrl = string.Empty;
        /// <summary>
        /// MongoDB_MP_Config
        /// </summary>
        public static string MongoDB_MP_Config = string.Empty;

        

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
                var configPath = "D:\\SystemConfig\\home.api10.mallcoo.cn";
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
                    //Site_MP_Home = ConfigurationManager.AppSettings[nameof(Site_MP_Home)];
                    Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];
                    Service_Coupon_v2 = ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];
                    Couponthird_Service = ConfigurationManager.AppSettings[nameof(Couponthird_Service)];
                    Service_Lottery = ConfigurationManager.AppSettings[nameof(Service_Lottery)];
                    MallcooPayUrl = ConfigurationManager.AppSettings[nameof(MallcooPayUrl)];


                    Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
                    //Site_MP_UserCenter = ConfigurationManager.AppSettings[nameof(Site_MP_UserCenter)];
                    //Site_Park = ConfigurationManager.AppSettings[nameof(Site_Park)];
                    Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];
                    Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];
                    Api_Project = ConfigurationManager.AppSettings[nameof(Api_Project)];
                    Service_MP= ConfigurationManager.AppSettings[nameof(Service_MP)];
                    Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
                    #endregion

                    Site_MP_Home = ConfigItem.ContainsKey(nameof(Site_MP_Home)) ? ConfigItem[nameof(Site_MP_Home)] : string.Empty;
                    Service_MemberPro = ConfigurationManager.AppSettings[nameof(Service_MemberPro)];

                    #region ConfigDB配置走本地webconfig配置
                    DBConfigHelp.MongoDB_MP_Config = System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_Config)].ConnectionString;// ConfigurationManager.AppSettings[nameof(MongoDB_MP_Config)];
                    #endregion


                    //Service_Coupon = ConfigItem.ContainsKey(nameof(Service_Coupon)) ? ConfigItem[nameof(Service_Coupon)] : string.Empty;
                    //Service_User = ConfigItem.ContainsKey(nameof(Service_User)) ? ConfigItem[nameof(Service_User)] : string.Empty;          
                    //Site_MP_UserCenter = ConfigItem.ContainsKey(nameof(Site_MP_UserCenter)) ? ConfigItem[nameof(Site_MP_UserCenter)] : string.Empty;
                    //Site_Park = ConfigItem.ContainsKey(nameof(Site_Park)) ? ConfigItem[nameof(Site_Park)] : string.Empty;
                    //Service_OPService = ConfigItem.ContainsKey(nameof(Service_OPService)) ? ConfigItem[nameof(Service_OPService)] : string.Empty;
                    //Service_Mall = ConfigItem.ContainsKey(nameof(Service_Mall)) ? ConfigItem[nameof(Service_Mall)] : string.Empty;
                    //Api_Project = ConfigItem.ContainsKey(nameof(Api_Project)) ? ConfigItem[nameof(Api_Project)] : string.Empty;
                    //Service_MessageCenter = ConfigItem.ContainsKey(nameof(Service_MessageCenter)) ? ConfigItem[nameof(Service_MessageCenter)] : string.Empty;
                }
            }

            //设置本地数据
            if (EnvironmentType == 10 && ConfigItem.Count == 0)
            {
                //ConfigItem.Add(nameof(Site_MP_Home), ConfigurationManager.AppSettings[nameof(Site_MP_Home)]);
                //Site_MP_Home = ConfigurationManager.AppSettings[nameof(Site_MP_Home)];

                ConfigItem.Add(nameof(Service_Coupon), ConfigurationManager.AppSettings[nameof(Service_Coupon)]);
                Service_Coupon = ConfigurationManager.AppSettings[nameof(Service_Coupon)];

                ConfigItem.Add(nameof(Service_Coupon_v2), ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)]);
                Service_Coupon_v2 = ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];

                ConfigItem.Add(nameof(Couponthird_Service), ConfigurationManager.AppSettings[nameof(Couponthird_Service)]);
                Couponthird_Service = ConfigurationManager.AppSettings[nameof(Couponthird_Service)];

                ConfigItem.Add(nameof(Service_Lottery), ConfigurationManager.AppSettings[nameof(Service_Lottery)]);
                Service_Lottery = ConfigurationManager.AppSettings[nameof(Service_Lottery)];

                ConfigItem.Add(nameof(MallcooPayUrl), ConfigurationManager.AppSettings[nameof(MallcooPayUrl)]);
                MallcooPayUrl = ConfigurationManager.AppSettings[nameof(MallcooPayUrl)];



                ConfigItem.Add(nameof(Service_User), ConfigurationManager.AppSettings[nameof(Service_User)]);
                Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

                //ConfigItem.Add(nameof(Site_MP_UserCenter), ConfigurationManager.AppSettings[nameof(Site_MP_UserCenter)]);
                //Site_MP_UserCenter = ConfigurationManager.AppSettings[nameof(Site_MP_UserCenter)];

                //ConfigItem.Add(nameof(Site_Park), ConfigurationManager.AppSettings[nameof(Site_Park)]);
                //Site_Park = ConfigurationManager.AppSettings[nameof(Site_Park)];

                ConfigItem.Add(nameof(Service_OPService), ConfigurationManager.AppSettings[nameof(Service_OPService)]);
                Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

                ConfigItem.Add(nameof(Service_Mall), ConfigurationManager.AppSettings[nameof(Service_Mall)]);
                Service_Mall = ConfigurationManager.AppSettings[nameof(Service_Mall)];

                ConfigItem.Add(nameof(Api_Project), ConfigurationManager.AppSettings[nameof(Api_Project)]);
                Api_Project = ConfigurationManager.AppSettings[nameof(Api_Project)];

                ConfigItem.Add(nameof(Service_MP), ConfigurationManager.AppSettings[nameof(Service_MP)]);
                Service_MP = ConfigurationManager.AppSettings[nameof(Service_MP)];

                ConfigItem.Add(nameof(Service_MessageCenter), ConfigurationManager.AppSettings[nameof(Service_MessageCenter)]);
                Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)].ConnectionString);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_PP_Mallcoo), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_PP_Mallcoo)].ConnectionString);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_UserCenter)].ConnectionString);

                ConfigItem.Add(nameof(Service_MemberPro), ConfigurationManager.AppSettings[nameof(Service_MemberPro)]);
                Service_MemberPro = ConfigurationManager.AppSettings[nameof(Service_MemberPro)];
            }

            //Mc.Mall.ClientApp.Service.Util.Common.Site_MP_Home = Site_MP_Home;
            //Mc.Mall.ClientApp.Service.Util.Common.Site_MP_UserCenter = Site_MP_UserCenter;
            //Mc.Mall.ClientApp.Service.Util.Common.Site_Park = Site_Park;

            DBConfigHelp.Init(ConfigItem);
        }
    }
}
