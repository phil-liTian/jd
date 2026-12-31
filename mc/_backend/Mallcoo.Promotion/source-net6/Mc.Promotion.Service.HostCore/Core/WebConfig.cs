using Mc.Promotion.BaseRepository;

namespace Mc.Promotion.Service.HostCore.Core
{
    public class WebConfig
    {
        #region 固定配置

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
        public static readonly string Service_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        #region kafka配置
        public static readonly string SystemID = "Hui_Service";
        public static readonly string SystemName = "优惠活动服务接口";
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        #endregion

        /// <summary>
        /// 卡券系统接口服务 2.0
        /// </summary>
        public static string Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];
        /// <summary>
        /// 用户
        /// </summary>
        public static string Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 
        /// </summary>
        public static string TSPAppID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TSP:AppID"];
        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string ParkDiscount_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(ParkDiscount_Service)];
        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Park_Discount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Park_Discount)];
        /// <summary>
        /// 发票中心
        /// </summary>
        public static string InvoiceCenter_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(InvoiceCenter_API)];
        /// <summary>
        /// 付费会员中心
        /// </summary>
        public static string Service_VIP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_VIP)];
        /// <summary>
        /// 活动前端地址
        /// </summary>
        public static string Hui_Fore_End = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Hui_Fore_End)];
        /// <summary>
        /// 消息队列连接字符串
        /// </summary>
        public static string RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];

        /// <summary>
        /// 支付中心
        /// </summary>
        public static string Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];

        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)+":ConnectionString"]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion

        /// <summary>
        /// 获取环境
        /// </summary>
        /// <returns></returns>
        public static string GetDemain()
        {
            if(EnvironmentType == 2)
            {
                return "";
            }else if (EnvironmentType == 1)
            {
                return "-p";
            }
            else
            {
                return "-t";
            }
        }
    }
}
