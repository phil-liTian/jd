using Mc.Promotion.BaseRepository;

namespace Mc.Promotion.MPAPI.HostCore.Core
{
    /// <summary>
    /// 配置信息
    /// </summary>
    public class WebConfig
    {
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

        #region kafka配置
        /// <summary>
        /// 
        /// </summary>
        public static readonly string SystemID = "Hui_MP";
        /// <summary>
        /// 
        /// </summary>
        public static readonly string SystemName = "活动后台接口";
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        #endregion
        /// <summary>
        /// 
        /// </summary>
        public static readonly string ServiceDomain_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(ServiceDomain_MPAuth)];
        /// <summary>
        /// 
        /// </summary>
        public static readonly string PMS_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(PMS_Service)];
        /// <summary>
        /// 
        /// </summary>
        public static readonly string SwaggerSetting_Proxy = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SwaggerSetting:Proxy"];

        /// <summary>
        /// 券
        /// </summary>
        public static readonly string Coupon_Service2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Coupon_Service2)];
        /// <summary>
        /// 用户
        /// </summary>
        public static readonly string User_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(User_Service)];


        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall) + ":ConnectionString"]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_Host)]);
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.Promotion_Redis_DB)]);
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion

    }
}
