using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Util;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.ExportProviders
{
    public interface IExportProvider
    {
        Task<string> Export(string queryModel,long userId);
    }

    public abstract class ExportProvider<T> : IExportProvider
    {
        readonly Log _log;

        protected ExportProvider(Log log)
        {
            _log = log;
        }

        public async Task<string> Export(string queryModel, long userId)
        {

            List<T> list;
            List<T> SingleExcelList = new List<T>();
            int pageIndex = 0;
            int excelIndex = 0;

            string downloadPath = "";
            string tempPath = Path.Combine(ExportConst.TempPath, "Temp", Guid.NewGuid().ToString()) + "/";
            do
            {
                list = await GetList(queryModel, pageIndex, 1000,userId: userId);
                SingleExcelList.AddRange(list);
                if (pageIndex == 0 && list.Count == 0)
                {
                    throw new Exception(ExportConst.ArgumentNoData);
                }
                if (SingleExcelList.Count() >= ExportConst.Limit || list.Count() < 1000)
                {
                    var table = SingleExcelList.ToDataTable(GetMapper());
                    string fileName = $"{GetFileName()}_{excelIndex}({DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}).xls";
                    excelIndex++;
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempPath, fileName);
                    SingleExcelList.Clear();
                }
                pageIndex++;
            } while (list.Count == 1000);
            //对生成的Excel进行压缩，并取得压缩后的文件名称
            string errStr = "";
            var saveFileName = GetFileName() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            var saveDirectory = Path.Combine(ExportConst.TempPath, "Release");
            if (!System.IO.Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
            bool issure = Mc.Web.Util.Zip.ZipFile(tempPath, Path.Combine(saveDirectory, saveFileName), out errStr, "");
            if (!issure)
            {
                _log.Error($"压缩文件出错：{errStr}");
                throw new Exception("压缩文件出错");
            }
            //删除临时导出目录
            ExportHelper.DeleteFolder(tempPath);
            //修改导出状态

            //上传文件至Upload3站点
            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "Tuan", Path.Combine(saveDirectory, saveFileName) + ".zip");

            if (string.IsNullOrEmpty(uploadResult.Item1))
            {
                var ossFileName = GetFileName() + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
                downloadPath = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                return downloadPath;
            }
            else
            {
                _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                throw new Exception("文件上传OSS失败");
            }
        }

        protected abstract Task<List<T>> GetList(string queryModel, int pageIndex, int limit,long userId = 0);
        protected abstract Dictionary<string, string> GetMapper();
        protected abstract string GetFileName();
    }
}
