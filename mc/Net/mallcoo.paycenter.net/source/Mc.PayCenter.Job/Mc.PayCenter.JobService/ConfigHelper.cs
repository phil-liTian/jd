using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public static class ConfigHelper
    {
        /// <summary>
        /// 导出数据最大数量
        /// </summary>
        public static int MaxExportCount = Convert.ToInt32(GlobalConfigContainerUtil.Instance().MaxExportCount);

        /// <summary>
        /// 导出数据存放目录
        /// </summary>
        public static string ExportPath = GlobalConfigContainerUtil.Instance().ExportPath;

        /// <summary>
        /// 导出单次查询数据的数量
        /// </summary>
        public static int SingleQueryCount = Convert.ToInt32(GlobalConfigContainerUtil.Instance().SingleQueryCount);

        /// <summary>
        /// 下载导出数据的站点地址
        /// </summary>
        public static string DownloadExportSiteUrl = GlobalConfigContainerUtil.Instance().DownloadExportSiteUrl;

    }
}
