using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Promotion.TaskWorkerService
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

        #endregion
        public static readonly string SystemID = "Hui_Task";
        public static readonly string SystemName = "优惠活动服务任务";


        //public static string Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
        public static string Service_MessageCenter2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter2)];

        public static string Service_Coupon_v2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)];

        public static string Service_Mall = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];

        public static string Service_Pay = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];

        public static string Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];

        public static string ParkDiscount_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(ParkDiscount_Service)];

        public static string Park_Discount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Park_Discount)];

        public static string RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];

        public static string Tuan_Sservice = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Tuan_Sservice)];

        public static string RabbitMq_Activity_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Activity_String)];

        public static string MPUserService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(MPUserService)];

        #region 初始化配置信息

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            string Park_Discoun1t = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Park_Discount)];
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
