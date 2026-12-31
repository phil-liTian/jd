using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 查询用户授权任务
    /// </summary>
    [DependencyIoc(typeof(QueryUserAuthorizationsJob))]
    public class QueryUserAuthorizationsJob : JobBase<QueryUserAuthTask>
    {
        readonly IQueryUserAuthTaskRepository _repository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public QueryUserAuthorizationsJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 8, 1000, 50)
        {
            services = _services;
            _repository = ObjectFactory.GetInstance<IQueryUserAuthTaskRepository>(_services);

        }

        protected override Task<QueryUserAuthTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(QueryUserAuthTask task, CancellationTokenSource token)
        {
            //验证状态，防止错误一直运行下去
            var verifyState= await IncremTaskCount(task);
            if (verifyState)
            {
                return true;
            }
            if (task.OffLineChannel == Enum.OffLinePayChannel.None)
            {
                return true;
            }
            IOfflineAccountProvider provider = ObjectFactory.GetInstance<IOfflineAccountProvider>(services,task.OffLineChannel);
            if (provider == null)
            {
                task.ErrMsg += Enum.ResponseCode.ChannelNotSupportFund.Description();
                return await IncremTaskCount(task);
            }
            var taskResult = await provider.DoQueryUserSign(task);
            if (taskResult.IsSuccess)
            {
                return true;
            }
            else
            {
                task.ErrMsg = taskResult.Message;
            }

            return await IncremTaskCount(task);

        }
        protected override Task UnLockTask(QueryUserAuthTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task RemoveTask(QueryUserAuthTask task)
        {
            return _repository.Remove(task.ID);
        }

        private async Task<bool> IncremTaskCount(QueryUserAuthTask task)
        {
            try
            {
                if (task.RetryCount > 3)
                {
                    return true;
                }
                task.Interval *= 2;
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _repository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
