using Quartz;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace WuYue.BI.Api.Util.Job
{
    public class TempClearJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                string exportFloder = System.Web.Hosting.HostingEnvironment.MapPath(Util.ConstData.ExportTempFolder);
                string downloadFloder = System.Web.Hosting.HostingEnvironment.MapPath(Util.ConstData.DownloadTempFloder);
                DateTime time = DateTime.Now.Date.AddDays(-7);
                if (Directory.Exists(exportFloder))
                {
                    DeleteFiles(exportFloder, time);
                }
                if (Directory.Exists(downloadFloder))
                {
                    DeleteFiles(downloadFloder, time);
                }
            }
            catch { }
        }

        /// <summary>
        /// 删除文件及目录
        /// </summary>
        /// <param name="path">路径</param>
        /// <param name="time">最后访问时间</param>
        private void DeleteFiles(string path, DateTime time)
        {
            var filePaths = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            if (filePaths.Length > 0)
            {
                foreach (var filePath in filePaths)
                {
                    var file = new FileInfo(filePath);
                    if (file.LastAccessTime < time)
                    {
                        file = null;
                        File.Delete(filePath);
                    }
                }
            }
            var folderPaths = Directory.GetDirectories(path);
            if (folderPaths.Length > 0)
            {
                foreach (var folderPath in folderPaths)
                {
                    if (Directory.GetFiles(folderPath).Length == 0)
                    {
                        Directory.Delete(folderPath);
                    }
                }
            }
        }
    }
}