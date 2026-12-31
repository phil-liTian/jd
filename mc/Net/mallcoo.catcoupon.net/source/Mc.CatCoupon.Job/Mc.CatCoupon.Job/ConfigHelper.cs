using Mallcoo.AspNetCore;


namespace Mc.CatCoupon.Job
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public static class ConfigHelper
    {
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

        #region 本地配置

        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(ConfigurationManager.AppSettings["MaxExportCount"].Trim());

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(ConfigurationManager.AppSettings["SingleQueryCount"].Trim());

        /// <summary>
        /// 获取消息队列时间间隔（毫秒）
        /// </summary>
        public static double GetQueueTime = Convert.ToDouble(ConfigurationManager.AppSettings["GetQueueTime"].Trim());

        /// <summary>
        /// 导出数据存放目录
        /// </summary>
        public static string ExportPath = ConfigurationManager.AppSettings["ExportPath"].Trim();
       
        /// <summary>
        /// 下载导出数据的站点地址
        /// </summary>
        public static string DownloadExportSiteUrl = ConfigurationManager.AppSettings["DownloadExportSiteUrl"].Trim();

        /// <summary>
        /// 每日一次的任务执行时间
        /// </summary>
        public static string TaskTimes = ConfigurationManager.AppSettings["TaskTimes"].ToString();

        /// <summary>
        /// 券解冻时间间隔
        /// </summary>
        public static double UnFreezeTime = Convert.ToDouble(ConfigurationManager.AppSettings["UnFreezeTime"]);
       
        /// <summary>
        ///猫管家图文消息发送时间间隔（毫秒）
        /// </summary>
        public static double MallNewsMessageSendTaskTime =
            Convert.ToDouble(ConfigurationManager.AppSettings["MallNewsMessageSendTaskTime"].Trim());


        /// <summary>
        /// Upload URL
        /// </summary>
        public static string Site_Upload = ConfigurationManager.AppSettings["Site_Upload"].Trim();
        #endregion

        #region 动态配置

        /// <summary>
        /// 消息中心服务地址
        /// </summary>
        public static string Service_MessageCenter = string.Empty;

        /// <summary>
        /// 卡券2服务
        /// </summary>
        public static string Service_Coupon2 = string.Empty;

        /// <summary>
        /// 用户中心服务地址
        /// </summary>
        public static string Service_User = string.Empty;

        #endregion

        #region 默认构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        static ConfigHelper()
        {
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
            Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];
            Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
        }

        #endregion
    }
}
