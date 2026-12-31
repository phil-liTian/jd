using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.ExportProviders
{
    public interface IExportProvider
    {
        Task<string> Export(string queryModel);
    }

    public abstract class ExportProvider<T> : IExportProvider
    {
        readonly Log _log;

        protected ExportProvider(Log log)
        {
            _log = log;
        }

        public async Task<string> Export(string queryModel)
        {
            
            List<T> list;
            int pageIndex = 0;
            string downloadPath = "";
            string tempPath = Path.Combine(ExportConst.TempPath, "Temp", Guid.NewGuid().ToString())+"/";

            //是否导出文件
            bool isExport = false;


            /// <summary>
            /// 压缩文件后缀
            /// </summary>
            string UnZipFilePostfix = ".rar";
            do
            {
                list = await GetList(queryModel, pageIndex, ExportConst.Limit);
                //if (pageIndex == 0 && list.Count == 0)
                //    throw new Exception(string.Format(ExportConst.ArgumentNoData, queryModel));
                if (list.Count > 0)
                {
                    isExport = true;
                    var table = list.ToDataTable(GetMapper());
                    string fileName = $"{GetFileName()}_{pageIndex}({DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}).xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempPath, fileName);
                }
                pageIndex++;
            } while (list.Count == ExportConst.Limit);
            //如果有导出文件，对生成的Excel进行压缩，并取得压缩后的文件名称     
            if (isExport)
            {
                string errStr = "";
                var saveFileName = GetFileName() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                var saveDirectory = Path.Combine(ExportConst.TempPath, "Release");
                if (!System.IO.Directory.Exists(saveDirectory))
                {
                    Directory.CreateDirectory(saveDirectory);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(tempPath, Path.Combine(saveDirectory, saveFileName), UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    throw new Exception("压缩文件出错");
                }
                //删除临时导出目录
                ExportHelper.DeleteFolder(tempPath);
                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", ExportConst.TempPath + "Release/" + saveFileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "支付中心线下导出_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    //修改导出状态
                    downloadPath = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }         
            return downloadPath;
        }

        protected abstract Task<List<T>> GetList(string queryModel, int pageIndex, int limit);
        protected abstract List<ConvertInfo> GetMapper();
        protected abstract string GetFileName();
    }
}
