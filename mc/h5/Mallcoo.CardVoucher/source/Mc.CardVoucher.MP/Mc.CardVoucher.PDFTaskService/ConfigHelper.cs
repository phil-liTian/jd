using Mc.CardVoucher.Repository;
using Mc.Config.Service.Client;
//using Mc.Config.Service.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.PDFTaskService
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

        /// <summary>
        /// 项目存放路径
        /// </summary>
        public static string ProjectPath = ConfigurationManager.AppSettings["ProjectPath"];

        /// <summary>
        /// 获取消息队列时间间隔（毫秒）
        /// </summary>
        public static double GetQueueTime = Convert.ToDouble(ConfigurationManager.AppSettings["GetQueueTime"].Trim());

        /// <summary>
        /// 获取推送消息队列时间间隔（毫秒）
        /// </summary>
        public static double GetPushQueueTime = Convert.ToDouble(ConfigurationManager.AppSettings["GetPushQueueTime"].Trim());

        /// <summary>
        /// 修改券审核状态时间间隔（毫秒）
        /// </summary>
        public static double UpdateCheckStateTime = Convert.ToDouble(ConfigurationManager.AppSettings["UpdateCheckStateTime"].Trim());

        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(ConfigurationManager.AppSettings["MaxExportCount"].Trim());

        /// <summary>
        /// 导出数据存放目录
        /// </summary>
        public static string ExportPath = ConfigurationManager.AppSettings["ExportPath"].Trim();

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"].Trim();

        /// <summary>
        /// 生成PDF的模版目录
        /// </summary>
        public static string PDFTempPath = ConfigurationManager.AppSettings["PDFTempPath"].Trim();

        /// <summary>
        /// 下载PDF的目录
        /// </summary>
        public static string ExportPDFPath = ConfigurationManager.AppSettings["ExportPDFPath"].Trim();

        /// <summary>
        /// pdf下载地址
        /// </summary>
        public static string ExportPDFSiteUrl = ConfigurationManager.AppSettings["ExportPDFSiteUrl"].Trim();

        /// <summary>
        /// PDF任务生成时间间隔
        /// </summary>
        public static double GenerateCodePDFTime = Convert.ToDouble(ConfigurationManager.AppSettings["GenerateCodePDFTime"].Trim());

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(ConfigurationManager.AppSettings["SingleQueryCount"].Trim());

        /// <summary>
        /// 下载导出数据的站点地址
        /// </summary>
        public static string DownloadExportSiteUrl = ConfigurationManager.AppSettings["DownloadExportSiteUrl"].Trim();

        /// <summary>
        /// 导出文件保存天数
        /// </summary>
        public static int ExportSaveDays = Convert.ToInt32(ConfigurationManager.AppSettings["ExportSaveDays"].Trim());

        /// <summary>
        /// 每日一次的任务执行时间
        /// </summary>
        public static string TaskTimes = ConfigurationManager.AppSettings["TaskTimes"].ToString();

        /// <summary>
        /// OpService
        /// </summary>
        public static string Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];

        /// <summary>
        /// 消息中心服务地址
        /// </summary>
        public static string Service_MessageCenter = ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];

        /// <summary>
        /// 消息中心服务地址
        /// </summary>
        public static string Service_UCode = ConfigurationManager.AppSettings[nameof(Service_UCode)];

        /// <summary>
        /// 卡券后台地址
        /// </summary>
        public static string Site_Coupon = ConfigurationManager.AppSettings[nameof(Site_Coupon)];



        /// <summary>
        /// 券Vcode时间间隔（毫秒）
        /// </summary>
        public static double UpdateVcodeTime = Convert.ToDouble(ConfigurationManager.AppSettings["UpdateVcodeTime"].Trim());

        static ConfigHelper()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }
    }
}
