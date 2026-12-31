using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 完结分账状态查询
    /// </summary>
    [DependencyIoc(typeof(FinishOrderSharingStatusQueryJob))]
    public class FinishOrderSharingStatusQueryJob : JobBase<FinishSharingOrderStatusQueryTask>
    {
        readonly IFinishSharingOrderStatusQueryTaskRepository _repository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        /// <summary>
        /// 解冻查询一般来说要一分钟才能执行完，这边改成20s执行一次查询任务
        /// </summary>
        public FinishOrderSharingStatusQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 1000, 20)
        {
            services = _services;
            _repository = ObjectFactory.GetInstance<IFinishSharingOrderStatusQueryTaskRepository>(_services);
        }

        protected override Task<FinishSharingOrderStatusQueryTask> GetJobTask(int secons)
        {
            return _repository.GetOneTask(secons);
        }

        protected override Task RemoveTask(FinishSharingOrderStatusQueryTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(FinishSharingOrderStatusQueryTask task, CancellationTokenSource token)
        {
            var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,task.Channel);
            if (provider == null)
            {
                return true;
            }
            return await provider.FinishOrderSharingQuery(task);
        }

        protected override Task UnLockTask(FinishSharingOrderStatusQueryTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}
