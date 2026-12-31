using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 导出数据的通用类
    /// </summary>
    public class ExportCore
    {
        #region GetInstance
        private static Lazy<ExportCore> _lazy = new Lazy<ExportCore>(() => { return new ExportCore(); });
        public static ExportCore GetInstance
        {
            get { return _lazy.Value; }
        }
        private ExportCore() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private UserExportTaskRepository ExportTaskRep
        {
            get { return RepositoryContainer.Resolve<UserExportTaskRepository>(); }
        }
        #endregion

        #region 导出任务数据 状态变化

        #region 把任务状态改为失败
        /// <summary>
        /// 把任务状态改为失败
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Failure(UserExportTask uet)
        {
            await ExportTaskRep.Failure(uet);
        }
        #endregion

        #region 把任务状态改为成功
        /// <summary>
        /// 把任务状态改为成功
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Success(UserExportTask uet)
        {
            await ExportTaskRep.Success(uet);
        }
        #endregion

        #region 把任务状态改为导出中
        /// <summary>
        /// 把任务状态改为导出中
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task ExportIn(UserExportTask uet)
        {
            await ExportTaskRep.ExportIn(uet);
        }
        #endregion

        #region 检查此导出任务是否已经执行
        /// <summary>
        /// 检查此导出任务是否已经执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns>false :尚未执行 true :已经执行过</returns>
        public async Task<bool> CheckExportIn(long id)
        {
            var data = await ExportTaskRep.GetAsync(p => p.ID == id).ConfigureAwait(false);
            if (data.Status == ExportTaskStatus.Queue)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #endregion

        /// <summary>
        /// 记录导出数据量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task RecordDataCount(long id, long count)
        {
            await ExportTaskRep.RecordDataCount(id, count);
        }

        /// <summary>
        /// 判断当前导出的文件是否存在
        /// </summary>
        /// <param name="tempPath">当前导出文件路径</param>
        /// <returns></returns>
        public bool IsFileExits(string tempPath)
        {
            return System.IO.Directory.Exists(tempPath) && System.IO.Directory.GetFiles(tempPath, "*.xls").Length > 0;
        }

        #region 导出文件上传到阿里云OSS

        public async Task UploadFile(string fileKey, string tempPath, string saveAbsolutePath, string zipNamePrefix, UserExportTask exportTask)
        {
            if (!IsFileExits(tempPath))
            {
                exportTask.Desc = "生成失败，异常原因：【服务器异常】";
                await Failure(exportTask).ConfigureAwait(false);
                return;
            }

            #region 对生成的Excel进行压缩，并取得压缩后的文件名称
            string fileName = YaSuoJieYa.YaSuoFiles(zipNamePrefix, saveAbsolutePath, tempPath);
            if (File.Exists(saveAbsolutePath + fileName))
            {
                exportTask.Desc = ".";
                //删除临时导出目录
                Mc.CardVoucher.Entity.Util.DeleteFolder(tempPath);
            }
            else
            {
                exportTask.Desc = "..";
                fileName = YaSuoJieYa.YaSuoFiles(zipNamePrefix, saveAbsolutePath, tempPath);
            }
            #endregion

            #region 将压缩包上传到阿里云OSS
            Tuple<string, string, string> uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ConfigHelper.Site_Upload, fileKey, saveAbsolutePath + fileName, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
            if (!string.IsNullOrEmpty(uploadResult.Item1))
            {
                exportTask.Desc = "生成失败，异常原因：【" + uploadResult.Item1 + "】";
                await Failure(exportTask).ConfigureAwait(false);
                return;
            }
            #endregion

            #region 记录导出成功信息
            exportTask.Desc = "导出成功" + exportTask.Desc;
            exportTask.DownloadUrl = uploadResult.Item2 + "?alias=" + fileName;
            await Success(exportTask);
            #endregion

            //删除压缩文件
            System.IO.Directory.Delete(saveAbsolutePath, true);
        }
        #endregion
    }
}
