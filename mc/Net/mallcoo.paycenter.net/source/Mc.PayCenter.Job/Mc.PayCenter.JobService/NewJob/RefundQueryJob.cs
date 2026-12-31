using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(RefundQueryJob))]
    public class RefundQueryJob : JobBase<RefundQueryTask>
    {
        readonly IRefundOrderRepository _repository;
        readonly IRefundQueryTaskRepository _refundQueryTaskRepository;
        private PaymentProviderFactory paymentProviderFactory;

        public RefundQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 1000, 50)
        {
            _repository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _refundQueryTaskRepository = ObjectFactory.GetInstance<IRefundQueryTaskRepository>(_services);
            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }
        protected override Task<RefundQueryTask> GetJobTask(int secons)
        {
            return _refundQueryTaskRepository.GetOneJob(secons);
        }

        protected override async Task<bool> RunTask(RefundQueryTask task, CancellationTokenSource token)
        {
            var refundOrder = await _repository.GetAsync(task.ID);
            if (refundOrder?.State != RefundState.Refunding)
            {
                await _refundQueryTaskRepository.Remove(task.ID);
                return true;
            }
            var provider = await paymentProviderFactory.GetPayProvider(refundOrder.Channel);
            try
            {
                await provider.RefundQuery(refundOrder);
            }
            catch (Exception ex)
            {
                task.ErrorCount++;
                _log.Error($"退款查询任务，ID：{task.ID},错误：{ex}");
            }
            await IncremTaskCount(task);
            return false;
        }
        async Task IncremTaskCount(RefundQueryTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _refundQueryTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        protected override Task UnLockTask(RefundQueryTask task)
        {
            task.Locked = false;
            return _refundQueryTaskRepository.InsertOrUpdateAsync(task, false);
        }
        protected override Task RemoveTask(RefundQueryTask task)
        {
            return _refundQueryTaskRepository.Remove(task.ID);
        }
    }
}
