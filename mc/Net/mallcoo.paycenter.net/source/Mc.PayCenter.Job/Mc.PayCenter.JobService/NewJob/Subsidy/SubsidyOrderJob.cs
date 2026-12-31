using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 补差相关任务
    /// </summary>
    [DependencyIoc(typeof(SubsidyOrderJob))]
    public class SubsidyOrderJob : JobBase<SubsidyOrderTask>
    {
        private ISubsidyOrderTaskRepository subsidyOrderTaskRepository;
        private IPayOrderExtendRepository payOrderExtendRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SubsidyOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            services = _services;
            subsidyOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderTaskRepository>(_services);
            payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
        }

        protected override async Task<SubsidyOrderTask> GetJobTask(int secons)
        {
            //return null;
            return await subsidyOrderTaskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SubsidyOrderTask task)
        {
            await subsidyOrderTaskRepository.Remove(task.ID);
        }

        /// <summary>
        /// 执行单支付单的补差任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyOrderTask task, CancellationTokenSource token)
        {
         
            if (task.SharingChannel >0 ) {
                //合单支付补差场景
                var combineProvider = ObjectFactory.GetInstance<ICombineSubsidyProvider>(services, (int)task.SharingChannel);
                var subsidyCombineResult = await combineProvider.SubsidyCreateWithoutSettlement(task);
                if (!subsidyCombineResult)
                {
                    await IncremTaskCount(task);
                    return false;
                }
                return true;
            }
            var provider = ObjectFactory.GetInstance<ISubsidyProvider>(services, task.Channel);
            bool subsidyResult = await provider.SubsidyCreate(task);
            return subsidyResult;
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task<bool> IncremTaskCount(SubsidyOrderTask task)
        {
            try
            {
                if (task.Interval <= 0)
                {
                    task.Interval = 5;
                }
                task.Interval *= 2;
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                if (task.Interval >= 3600)
                {
                    task.Interval = 3600;
                }
                await subsidyOrderTaskRepository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        protected override async Task UnLockTask(SubsidyOrderTask task)
        {
            task.Locked = false;
            await subsidyOrderTaskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
