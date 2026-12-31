using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(SyncAddtionalOpenOrderJob))]
    public class SyncAddtionalOpenOrderJob : JobBase<SyncAddtionalOpenOrderTask>
    {
        readonly ISyncAddtionalOpenOrderTaskRepository _taskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SyncAddtionalOpenOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,1,waitMills: 1000, timeOfLock: 50)
        {
            _taskRepository = ObjectFactory.GetInstance<ISyncAddtionalOpenOrderTaskRepository>(_services);
            services = _services;
        }



        protected override Task<SyncAddtionalOpenOrderTask> GetJobTask(int timeOfLock)
        {
            return _taskRepository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 运行Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SyncAddtionalOpenOrderTask task, CancellationTokenSource token)
        {
            try
            {
                if (task.RetryCount > 1)
                {
                    task.ErrMsg += "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services,task.SyncApplyChannel);
                if (provider == null)
                {
                    task.ErrMsg += ResponseCode.ChannelNotSupportFund.Description();
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
                //关联商户进件
                var syncResult = await provider.SyncAddtionalOpenOrder(task.ShopAccountId, task.SyncApplyChannel);
                if (syncResult.IsSuccess)
                {
                    task.ErrMsg += syncResult.Message;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                else
                {
                    task.ErrMsg += syncResult.Message;
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _log.Info("进件提交异常：AccountId:{0},异常:{1}", task.ShopAccountId, ex);
                return true;
            }
        }
        protected override Task RemoveTask(SyncAddtionalOpenOrderTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(SyncAddtionalOpenOrderTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
