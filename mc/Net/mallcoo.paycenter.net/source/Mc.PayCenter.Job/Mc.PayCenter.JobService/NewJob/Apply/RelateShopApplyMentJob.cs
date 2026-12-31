using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 关联商户进件任务
    /// </summary>
    [DependencyIoc(typeof(RelateShopApplyMentJob))]
    public class RelateShopApplyMentJob : JobBase<SubmitRelateApplyTask>
    {

        readonly ISubmitRelateApplyTaskRepository _taskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public RelateShopApplyMentJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,waitMills: 1000, timeOfLock: 50)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<ISubmitRelateApplyTaskRepository>(_services);
        }


        protected override Task<SubmitRelateApplyTask> GetJobTask(int timeOfLock)
        {
            return _taskRepository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 运行Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubmitRelateApplyTask task, CancellationTokenSource token)
        {
            try
            {
                if (task.RetryCount > 1)
                {
                    task.ErrMsg += "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                IRelateProvider provider = ObjectFactory.GetInstance<IRelateProvider>(services,task.Type);
                if (provider == null)
                {
                    task.ErrMsg += ResponseCode.ChannelNotSupportFund.Description();
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
                //关联商户进件
                var submitResult = await provider.SubmitRelateApply(task.ShopAccountId, task.MallId, task.Type);
                if (submitResult.IsSuccess)
                {
                    task.ErrMsg += submitResult.Message;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                else
                {
                    task.ErrMsg += submitResult.Message;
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
        protected override Task RemoveTask(SubmitRelateApplyTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(SubmitRelateApplyTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
