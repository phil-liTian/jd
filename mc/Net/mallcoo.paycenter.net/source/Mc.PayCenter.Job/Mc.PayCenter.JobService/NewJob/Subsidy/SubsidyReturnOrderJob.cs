using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 补差回退任务
    /// </summary>
    [DependencyIoc(typeof(SubsidyReturnOrderJob))]
    public class SubsidyReturnOrderJob : JobBase<SubsidyReturnOrderTask>
    {
        ISubsidyReturnOrderTaskRepository subsidyReturnOrderTaskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SubsidyReturnOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,1, 200, 90)
        {
            subsidyReturnOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderTaskRepository>(_services);
            services = _services;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SubsidyReturnOrderTask> GetJobTask(int secons)
        {
            //return null;
            return await subsidyReturnOrderTaskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SubsidyReturnOrderTask task)
        {
            await subsidyReturnOrderTaskRepository.Remove(task.ID);
        }

        /// <summary>
        /// 执行实际的补差回退任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyReturnOrderTask task, CancellationTokenSource token)
        {
            ISubsidyProvider provider = ObjectFactory.GetInstance<ISubsidyProvider>(services,task.Channel);
            if (provider == null)
            {
                return true;//渠道不支持合单支付，暂时删掉
            }
            //这个返回值的基类需要修改，不能返回true代表删掉，不符合接口的设计规则
            return await provider.SubsidyReturn(task);
        }

        protected override async Task UnLockTask(SubsidyReturnOrderTask task)
        {
            task.Locked = false;
            await subsidyReturnOrderTaskRepository.InsertOrUpdateAsync(task);
        }
    }
}
