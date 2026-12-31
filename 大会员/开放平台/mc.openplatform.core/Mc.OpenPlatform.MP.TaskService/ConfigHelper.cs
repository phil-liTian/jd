
using Mc.OpenPlatform.Repository;
using Mallcoo.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.TaskService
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
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        #endregion

        #region 本地配置

        /// <summary>
        /// 项目存放路径
        /// </summary>
        public static string ProjectPath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ProjectPath"];

        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MaxExportCount"].Trim());

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SingleQueryCount"].Trim());

        /// <summary>
        /// 下载导出数据的站点地址
        /// </summary>
        public static string DownloadExportSiteUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DownloadExportSiteUrl"].Trim();

        /// <summary>
        /// 每日一次的任务执行时间
        /// </summary>
        public static string TaskTimes = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TaskTimes"].ToString();

        /// <summary>
        /// 获取消息队列时间间隔（毫秒）
        /// </summary>
        public static int GetQueueTime = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["GetQueueTime"].Trim());

        /// <summary>
        /// 文件上传基础路径
        /// </summary>
        public static string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBase"].ToString();

        /// <summary>
        /// 文件名下载基础路径
        /// </summary>
        public static string OssBaseUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["OssBaseUrl"].ToString();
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

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            //本地配置（不再依赖配置中心）
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_OpenPlatform_Ext)]);
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)]);

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }
    }
}
