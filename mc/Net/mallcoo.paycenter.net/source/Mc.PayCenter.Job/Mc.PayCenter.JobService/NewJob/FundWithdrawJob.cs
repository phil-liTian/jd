using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 提现订单查询
    /// </summary>
    [DependencyIoc(typeof(FundWithdrawJob))]
    public class FundWithdrawJob : JobBase<FundWithDrawTask>
    {
        readonly IFundWithDrawTaskRepository _repository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        /// <summary>
        /// 单线程执行，每次
        /// </summary>
        public FundWithdrawJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 2000, 60)
        {
            _repository = ObjectFactory.GetInstance<IFundWithDrawTaskRepository>(_services);
            services = _services;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override Task<FundWithDrawTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneTask(timeOfLock);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task RemoveTask(FundWithDrawTask task)
        {
            return _repository.Remove(task.ID);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(FundWithDrawTask task, CancellationTokenSource token)
        {
            var provider = ObjectFactory.GetInstance<IFundProvider>(services,task.Channel);
            if (provider == null)
            {
                return true;
            }
            return await provider.FundWithdrawStateQuery(task);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(FundWithDrawTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}
