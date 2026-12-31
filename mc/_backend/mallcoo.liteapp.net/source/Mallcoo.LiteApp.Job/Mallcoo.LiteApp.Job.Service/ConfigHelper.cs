using Mallcoo.LiteApp.Job.Service;
using System.Configuration;

namespace Mallcoo.LiteApp.Job.HostWins
{
    public class ConfigHelper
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
        /// 项目存放路径
        /// </summary>
        public static string ProjectPath = ConfigurationManager.AppSettings["ProjectPath"];


        #endregion

        #region 动态配置


        #endregion

        #region 默认构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        static ConfigHelper()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            //初始化数据库配置信息
            BaseService.InitDBConfig();
        }

        #endregion
    }
}
