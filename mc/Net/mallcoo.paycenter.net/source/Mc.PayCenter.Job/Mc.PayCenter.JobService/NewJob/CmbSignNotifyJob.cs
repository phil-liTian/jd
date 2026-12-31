using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 通知业务系统
    /// </summary>
    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(CmbSignNotifyJob))]
    public class CmbSignNotifyJob : JobBase<CmbUserSyncTask>
    {
        readonly ICmbUserSyncTaskRepository cmbSignSyncRep;
        public CmbSignNotifyJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 200, 50)
        {
            cmbSignSyncRep = ObjectFactory.GetInstance<ICmbUserSyncTaskRepository>(_services);
        }

        protected override Task<CmbUserSyncTask> GetJobTask(int secons)
        {
            return cmbSignSyncRep.GetOneJob(secons);
        }

        protected override async Task<bool> RunTask(CmbUserSyncTask task, CancellationTokenSource token)
        {
            if (task.State == NotifyState.Success)
            {
                await cmbSignSyncRep.Remove(task);
            }
            return await Notify(task);
        }

        protected override Task UnLockTask(CmbUserSyncTask task)
        {
            task.Locked = false;
            return cmbSignSyncRep.InsertOrUpdateAsync(task, false);
        }

        protected override Task RemoveTask(CmbUserSyncTask task)
        {
            return cmbSignSyncRep.Remove(task.ID);
        }

        private async Task<bool> Notify(CmbUserSyncTask task)
        {
            if (task.State != Enum.NotifyState.Watting)
            {
                return true;
            }
            if (task.RetryCount > 10)
            {
                task.State = NotifyState.OutOfRetryCount;
                await cmbSignSyncRep.InsertOrUpdateAsync(task);
                return true;
            }
            bool notifySuccess = false;
            try
            {
                string url = GlobalConfigContainerUtil.Instance().CmbSignNotifyUrl;
                string data = Newtonsoft.Json.JsonConvert.SerializeObject(new PostData()
                {
                    MallID = task.MallId,
                    UID = task.UserId
                });
                var resultContent = await HttpUtil.PostAsync(data, url, "application/json");
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<ResultData>(resultContent);
                notifySuccess = result.m == 1;

            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            if (notifySuccess)
            {
                //通知成功处理
                task.State = NotifyState.Success;
            }
            else
            {
                //通知失败处理 
                task.NextNotifyTime = DateTime.Now.AddSeconds(task.Interval);
                task.Interval *= 2;
                if (task.Interval > 3600)
                {
                    task.Interval = 3600;
                    task.NextNotifyTime = DateTime.Now.AddHours(1);
                }
            }
            task.RetryCount++;
            await cmbSignSyncRep.InsertOrUpdateAsync(task);
            return notifySuccess;
        }

        public class PostData
        {
            public long MallID { get; set; }
            public long UID { get; set; }
        }

        public class ResultData
        {
            public long m { get; set; }
        }
    }
}
