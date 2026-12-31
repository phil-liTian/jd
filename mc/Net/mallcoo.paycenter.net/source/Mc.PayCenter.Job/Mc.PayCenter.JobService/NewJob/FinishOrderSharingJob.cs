using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 异步完结分账
    /// </summary>
    [DependencyIoc(typeof(FinishOrderSharingJob))]
    public class FinishOrderSharingJob : JobBase<FinishSharingOrderTask>
    {
        readonly IFinishSharingOrderTaskRepository _repository;
        readonly ISubsidyOrderRepository subsidyOrderRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        /// <summary>
        /// 
        /// </summary>
        public FinishOrderSharingJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 1000, 50)
        {
            services = _services;
            _repository = ObjectFactory.GetInstance<IFinishSharingOrderTaskRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
        }

        protected override Task<FinishSharingOrderTask> GetJobTask(int secons)
        {
            return _repository.GetOneTask(secons);
        }

        protected override Task RemoveTask(FinishSharingOrderTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(FinishSharingOrderTask task, CancellationTokenSource token)
        {
            if (task.SharingChannel > 0) 
            {
                //合单支付完结场景
                return await RunCobineTask(task);
            }
            var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,task.Channel);
            if (provider == null)
            {
                return true;
            }
            return await provider.FinishOrderSharing(task);
        }

        private async Task<bool> RunCobineTask(FinishSharingOrderTask task)
        {
            try
            {
                var provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)task.SharingChannel);
                var response = await provider.FinishCombineOrderSharing(task);
                if (!response.IsSuccess)
                {
                    task.ErrMsg = response.Message;
                    task.NextExeTime = DateTime.Now.AddSeconds(30);
                    await _repository.InsertOrUpdateAsync(task);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _log.Error($"合并分账完结任务，ID：{task.ID},错误：{ex.Message}", ex);
                task.ErrMsg = ex.Message;
                task.NextExeTime = DateTime.Now.AddMinutes(10);
                await _repository.InsertOrUpdateAsync(task);
                return false;
            }
        }

        protected override Task UnLockTask(FinishSharingOrderTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}
