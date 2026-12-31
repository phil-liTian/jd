using Mc.MemberPro.MP.Repository.OtherSys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// Excel导出Service
    /// </summary>
    public class ExportService
    {

        #region Init
        /// <summary>
        /// Excel导出任务
        /// </summary>
        private readonly ExportExcelRepositoryAsync ExportExcelRepAsync;

        public ExportService(ExportExcelRepositoryAsync exportExcelRepositoryAsync)
        {
            this.ExportExcelRepAsync = exportExcelRepositoryAsync;
        }
        #endregion

        /// <summary>
        /// 创建一条下载任务
        /// </summary>
        /// <param name="mallID">shangchangID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="exportExcelType">导出类别</param>
        /// <returns></returns>
        public async Task<Mc.Mall.Entity.ExportExcel> CreateExportTask(long mallID, long userID, Mall.Enum.ExportExcelType exportExcelType)
        {
            Mc.Mall.Entity.ExportExcel exportExcel = new Mall.Entity.ExportExcel()
            {
                CreateTime = DateTime.Now,
                ExportExcelStatus = Mall.Enum.ExportExcelStatus.ExportIn,
                ExportExcelType = exportExcelType,
                ExportInTime = DateTime.Now,
                MallID = mallID,
                UID = userID,
            };

            await ExportExcelRepAsync.CreateExportTask(exportExcel);

            return exportExcel;
        }

        #region 将生成的多个文件打包成一个压缩包并上传到文件服务器上
        /// <summary>
        /// 将生成的多个文件打包成一个压缩包并上传到文件服务器上
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="tempFilePath">临时文件存放目录</param>
        /// <param name="type">当前导出类别</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns>完整的文件下载路径</returns>
        internal string ZipAndUpload(long userID, string tempFilePath, string type, DateTime nowTime)
        {
            #region 将多个文件打成ZIP压缩包
            string zipFileName = nowTime.ToString("yyyyMMddHHmmss") + ".zip";
            string zipFilePath = tempFilePath + zipFileName;
            string err = string.Empty;
            bool zipResult = Mc.Web.Util.Zip.ZipFile(tempFilePath, zipFilePath, out err);
            if (!zipResult) { throw new Exception(err); }
            #endregion

            #region 将zip压缩包上传到文件服务器上
            string fileKey = ServiceConfig.UploadBaseKey + "/" + type + "/" + userID;
            Tuple<string, string, string> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ServiceConfig.Site_Upload, fileKey, zipFilePath, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
            if (!string.IsNullOrEmpty(uploadResult.Item1)) { throw new Exception(uploadResult.Item1); }
            #endregion

            return uploadResult.Item2;
        }
        #endregion
    }
}
