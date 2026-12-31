using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Task.Repository;
using Mc.Coupon.Weixin.Util;
using System;
using System.Configuration;
using Mc.Util;
using Newtonsoft.Json;
using Mc.Coupon.Weixin.Task.Service.Redis;

namespace Mc.Coupon.Weixin.Task.Service.DownloadTask
{
    public class DownloadTaskService
    {
        #region 仓储
        private static ErrorLogRepoAsync errorLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepoAsync>();
            }
        }
        private static DownloadTaskRepoAsync downloadRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<DownloadTaskRepoAsync>();
            }
        }
        #endregion

        private const string KEY_EXCUTEDOWNLOAD_NAME = "DownloadTaskService_ExcuteDownload";

        /// <summary>
        /// 执行下载任务加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ExcuteDownloadLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXCUTEDOWNLOAD_NAME, 600, ExcuteDownload);
        }

        /// <summary>
        /// 执行下载任务
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ExcuteDownload()
        {
            var needDownload = await downloadRepo.GetNeedDownLoadAsync();
            if (needDownload.Count <= 0)
            {
                return;
            }
            foreach (var id in needDownload)
            {
                var task = await downloadRepo.GetOneAndUpdateStatus(id);
                if (task == null)
                {
                    return;
                }
                var result = await WebApi.Client.V1.WxCouponAPIClient.GetInstance.DownLoadStockFlow(new WebApi.ContractModel.V1.Stocks.DownloadParm
                {
                    MallID = task.MallID,
                    StockId = task.StockId,
                    TaskType = task.TaskType
                });
                if (result == null)
                {
                    await downloadRepo.UpdateDownloadStatus(task.ID, DownloadTaskStatus.DownLoadFaild);
                    continue;
                }
                if (result.Code == WebApi.Code.APIClientCode.Failure)
                {
                    task.TaskStatus = DownloadTaskStatus.DownLoadFaild;
                    task.Message += result.Message + ',';
                    await downloadRepo.UpdateDownloadTask(task);
                    continue;
                }
                if (result.Code == WebApi.Code.APIClientCode.Success)
                {
                    task.TaskStatus = DownloadTaskStatus.DownloadSuccess;
                    if (result.Data != null)
                    {
                        task.OssUrl = result.Data.OssUrl;
                        task.Amount = result.Data.Amount;
                        task.TotalCount = result.Data.TotalCount;
                        task.CouponCount = result.Data.CouponCount;
                        task.DownLoadTime = DateTime.Now;
                    }
                    await downloadRepo.UpdateDownloadTask(task);
                    continue;
                }
                if (result.Code == WebApi.Code.APIClientCode.DataIsNull)
                {
                    task.TaskStatus = DownloadTaskStatus.DownloadDataIsNull;
                    task.Message = result.Message;
                    await downloadRepo.UpdateDownloadTask(task);
                    continue;
                }
            }
        }
    }
}