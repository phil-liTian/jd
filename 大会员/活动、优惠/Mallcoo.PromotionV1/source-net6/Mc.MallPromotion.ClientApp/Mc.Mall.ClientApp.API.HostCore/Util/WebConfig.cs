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
        /// 支付中心
        /// </summary>
        public static string Service_Pay = string.Empty;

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

        ///// <summary>
        ///// 消息中心 
        ///// </summary>
        //public static string Service_MessageCenter = string.Empty;

        /// <summary>
        /// 消息中心 
        /// </summary>
        public static string Service_MessageCenter2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_MessageCenter2"];

        /// <summary>
        /// 标准版Home
        /// </summary>
        public static string Site_MP_Home = string.Empty;

        /// <summary>
        /// 付费会员 
        /// </summary>
        public static string Service_VIP = string.Empty;

        /// <summary>
        /// 支付完成后跳转的url
        /// </summary>
        public static string CompletePay_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CompletePay_Url"];

        /// <summary>
        /// 支付url
        /// </summary>
        public static string Pay_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Pay_Url"];

        /// <summary>
        /// 支付单过期时间（单位：分钟，最少 5 分钟）
        /// </summary>
        public static int Pay_ExpireMintues = int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Pay_ExpireMintues"]);
        /// <summary>
        /// 消息队列连接字符串
        /// </summary>
        public static string RabbitMq_Connection_String = string.Empty;

        /// <summary>
        /// 优惠
        /// </summary>
        public static string ParkDiscount_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscount_Service"];
        /// <summary>
        /// 开票业务
        /// </summary>
        public static string InvoiceCenter_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InvoiceCenter_API"];
        /// <summary>
        /// 活动优惠前端地址
        /// </summary>
        public static string Hui_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Hui_Url"];
        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Park_Discount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Park_Discount"];
        /// <summary>
        /// CommonService
        /// </summary>
        public static string Common_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Common_Service"];

        public static string CorsUrls = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CorsUrls"];
        public static string Hui_Host = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["HuiHost"];

        public static string Flow_Domain = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["FlowDomain"];
        /// <summary>
        /// 定制认证 service 地址，未配置时仅新认证查询失败
        /// </summary>
        public static string Service_Custom = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Custom)];

        /// <summary>滑块验证码</summary>
        public static string Common_Code_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Common_Code_Service"];
        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            /*if (EnvironmentType != 10)
            {
                //初始化配置系统客户端
                Mc.Config.Service.Client.ConfigAPIClient.Init(new RpcHttpClient(WebConfig.Service_Config));
                //配置文件存储路径
                //var configPath = "D:\\SystemConfig\\hui.api.mallcoo.cn";
                //创建文件夹
                //Mc.Web.Util.FileHelper.CreateAFolder(configPath);
                //设置配置文件地址
                Mc.Config.Service.Client.ConfigAPIClient.FileAddress = "hui-api-config.json";

                //获取配置信息
                var data = Mc.Config.Service.Client.ConfigAPIClient.GetInstance.GetByType(new Mc.Config.ContractModel.DTO.Config.GetByTypeParam() { type = (Mc.Config.Enum.SettingType)EnvironmentType });
                if (data.Code == Mc.Config.Code.Code.Success)
                {
                    ConfigItem = data.Data;

                    #region 非DB配置走本地webconfig配置
                    Service_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon)];
                    Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];
                    Couponthird_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Couponthird_Service)];
                    Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];

                    Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];
                    Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];
                    Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];
                    Api_Project = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)];
                    //Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
                    Service_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_VIP)];
                    RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];
                    #endregion

                    Site_MP_Home = ConfigItem.ContainsKey(nameof(Site_MP_Home)) ? ConfigItem[nameof(Site_MP_Home)] : string.Empty;
                    

                    //Redis
                    ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
                    ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
                }
            }*/

            //设置本地数据
          /*  if (EnvironmentType == 10 && ConfigItem.Count == 0)
            {*/
                ConfigItem.Add(nameof(Service_Coupon), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon)]);
                Service_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon)];

                ConfigItem.Add(nameof(Service_Coupon_v2), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)]);
                Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];

                ConfigItem.Add(nameof(Couponthird_Service), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Couponthird_Service)]);
                Couponthird_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Couponthird_Service)];

                ConfigItem.Add(nameof(Service_Pay), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)]);
                Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];

                ConfigItem.Add(nameof(Service_User), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)]);
                Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];

                ConfigItem.Add(nameof(Service_OPService), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)]);
                Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];

                ConfigItem.Add(nameof(Service_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)]);
                Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];

                ConfigItem.Add(nameof(Api_Project), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)]);
                Api_Project = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Api_Project)];

                //ConfigItem.Add(nameof(Service_MessageCenter), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)]);
                //Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

                ConfigItem.Add(nameof(Service_VIP), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_VIP)]);
                Service_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_VIP)];

                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall) + ":ConnectionString"]);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_PP_Mallcoo), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_PP_Mallcoo) + ":ConnectionString"]);
               
                //Redis
                ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
                ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);

                ConfigItem.Add(nameof(RabbitMq_Connection_String), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)]);
                RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];
          /*  }*/

            DBConfigHelp.Init(ConfigItem);
        }
    }
}
