using Mc.OpenPlatform.Repository;
using Mallcoo.AspNetCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Aigc.WebApi.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
        public static readonly string SystemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];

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
        /// Service_Open
        /// </summary>        
        public static readonly string Service_Open =Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Open)];

        /// <summary>
        /// Service_Open2
        /// </summary>        
        public static readonly string Service_Open2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Open2)];

        /// <summary>
        /// 配置aigc地址
        /// </summary>
        public static readonly string Service_Aigc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Aigc)];

        /// <summary>
        /// 配置aigc地址-超时时间
        /// </summary>
        public static int Service_Aigc_Timeout
        {
            get
            {
                return Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Aigc_Timeout)]);
            }
        }

        /// <summary>
        /// 应用ID
        /// </summary>
        public static readonly string AppID = string.Empty;
        /// <summary>
        /// 应用ID
        /// </summary>
        public static readonly string MallID = string.Empty;
        /// <summary>
        /// 公钥
        /// </summary>
        public static readonly string PublicKey = string.Empty;

        /// <summary>
        /// 基础信息
        /// </summary>
        public static readonly string BasicInfo = string.Empty;

        /// <summary>
        /// 时间戳(格式yyyyMMddHHmmss)
        /// </summary>
        public static readonly string TimeStamp = string.Empty;

        /// <summary>
        /// 签名字符串
        /// </summary>
        public static readonly string Sign = string.Empty;

        /// <summary>
        /// 传入数据
        /// </summary>
        public static readonly string Mc_JsonData = string.Empty;

        /// <summary>
        /// 日志追踪ID(第一次新增日志的主键ID)
        /// </summary>
        public static readonly string Mc_LogTraceID = string.Empty;

        #endregion


        #region 配置系统初始化的值

        /// c端站点
        /// </summary>
        public static string SiteDomain_WebSite = string.Empty;

        /// <summary>
        /// kafka配置
        /// </summary>
       public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        /// <summary>
        /// 是否重定向
        /// </summary>
        internal static readonly string IsRedirect = string.Empty;
        #endregion
                
        #region 初始化配置信息(WebApi)

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init2()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            if (EnvironmentType != 10)
            {
                SiteDomain_WebSite = "https://m.mallcoo.cn/";
            }

            if (EnvironmentType == 10)
            {
                SiteDomain_WebSite = "https://m-t.mallcoo.cn/";
            }

            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Log)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}
