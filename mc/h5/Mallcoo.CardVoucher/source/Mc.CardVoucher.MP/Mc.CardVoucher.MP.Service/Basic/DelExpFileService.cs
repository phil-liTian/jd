using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.CMS;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.OPService.ContractModel.WxCard;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.UniqueCode.Client;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using TemplateMessageService = Mc.MessageCenter.Client.Std.TemplateMessageService;
using System.IO;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 导出文件定期删除服务
    /// </summary>
    public class DelExpFileService
    {
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private static UserExportTaskRepository uetra = new UserExportTaskRepository();

        #region 导出文件定期删除

        /// <summary>
        /// 导出文件定期删除
        /// </summary>
        /// <param name="delpah">删除目录</param>
        /// <returns></returns>
        public async Task ExpiredFileDelete(string delpath, int exportSaveDays)
        {
            DateTime dt = DateTime.Now.AddDays(-exportSaveDays);
            if (!Directory.Exists(delpath))
            {
                return ;
            }
           
            foreach (var item in Directory.GetDirectories(delpath))
            {
                if (int.Parse(Path.GetFileName(item)) < dt.Year)
                {
                    DeleteDirectory(item, true);
                }

            }
            if (!Directory.Exists(delpath + dt.Year))
            {
                return;
            }
            foreach (var item in Directory.GetDirectories(delpath + dt.Year))
            {
                if (int.Parse(Path.GetFileName(item)) < dt.Month)
                {
                    DeleteDirectory(item, true);
                }
            }
            if (!Directory.Exists(delpath + dt.Year + "/" + dt.Month))
            {
                return;
            }
            foreach (var item in Directory.GetDirectories(delpath + dt.Year + "/" + dt.Month))
            {
                if (int.Parse(Path.GetFileName(item)) <= dt.Day)
                {
                    DeleteDirectory(item, true);
                }
            }

            await FileExpiredUpdate(exportSaveDays);
        }
        #endregion


        /// <summary>
        /// 过期删除
        /// </summary>
        /// <param name="exportSaveDays">保留时间</param>
        /// <returns></returns>
        private async Task FileExpiredUpdate(int exportSaveDays)
        {
            var dt = new DateTime(DateTime.Now.AddDays(-exportSaveDays).Year, DateTime.Now.AddDays(-exportSaveDays).Month, DateTime.Now.AddDays(-exportSaveDays).Day, 23, 59, 59, 997);
            var update = UserExportTaskRepository.Update
               .Set(nameof(UserExportTask.Status), Enum.ExportTaskStatus.Expired)
               .Set(nameof(UserExportTask.Desc), string.Format("服务器只保留{0}天，文件已删除", exportSaveDays));
            await uetra.UpdateManyAsync(p => p.Status == ExportTaskStatus.ExportSuccess && p.ExportInTime <= dt, update: update).ConfigureAwait(false);
        }


        public static void DeleteDirectory(string path)
        {
            DeleteDirectory(path, false);
        }

        public static void DeleteDirectory(string path, bool recursive)
        {
            // Delete all files and sub-folders?
            if (recursive)
            {
                // Yep... Let's do this
                var subfolders = Directory.GetDirectories(path);
                foreach (var s in subfolders)
                {
                    DeleteDirectory(s, recursive);
                }
            }

            // Get all files of the folder
            var files = Directory.GetFiles(path);
            foreach (var f in files)
            {
                // Get the attributes of the file
                var attr = File.GetAttributes(f);

                // Is this file marked as 'read-only'?
                if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    // Yes... Remove the 'read-only' attribute, then
                    File.SetAttributes(f, attr ^ FileAttributes.ReadOnly);
                }

                // Delete the file
                File.Delete(f);
            }

            // When we get here, all the files of the folder were
            // already deleted, so we just delete the empty folder
            Directory.Delete(path);
        }
    }
}
