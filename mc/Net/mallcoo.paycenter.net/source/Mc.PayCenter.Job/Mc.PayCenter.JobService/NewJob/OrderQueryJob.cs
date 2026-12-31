using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{

    [DependencyIoc(typeof(OrderQueryJob))]
    public class OrderQueryJob : JobBase<OrderQueryTask>
    {
        readonly IOrderQueryTaskRepository _repository;
        readonly IPaymentOrderRepository _orderRepository;
        private PaymentProviderFactory paymentProviderFactory;
        public OrderQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 1000, 50)
        {
            _repository = ObjectFactory.GetInstance<IOrderQueryTaskRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }

        protected override Task<OrderQueryTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneTask(timeOfLock);
        }

        protected override async Task<bool> RunTask(OrderQueryTask task, CancellationTokenSource token)
        {
            if (task.Channel != (int)PayChannel.WxPayNew && task.Channel != (int)PayChannel.JdaWhiteBill && task.Channel != (int)PayChannel.WxBusinessCirclePay)
            {
                var dOrder = await _orderRepository.GetAsync(task.OrderId);
                if (dOrder?.PayState != PayState.Paying && dOrder?.Channel != (int)PayChannel.AliNoSec && dOrder?.Channel != (int)PayChannel.WxNoSec && dOrder?.Channel != (int)PayChannel.CmbNoSecPay
                    && dOrder?.Channel != (int)PayChannel.WxPointNoSec)
                {
                    return true;
                }
            }
            //这边判断当前渠道有没有在后台配置渠道中，如果在并且启用，就是用通过渠道的方式
            IPayProvider provider = await paymentProviderFactory.GetPayProvider(task.Channel);
            await provider.OrderQuery(task);
            return await IncremTaskCount(task);
        }

        protected override Task RemoveTask(OrderQueryTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override Task UnLockTask(OrderQueryTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }

        async Task<bool> IncremTaskCount(OrderQueryTask task)
        {
            try
            {
                if (task.StopExecTime != null && task.StopExecTime < DateTime.Now)
                {
                    return true;
                }
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(3);
                await _repository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                //_log.Error(ex);
                return false;
            }
        }
    }
}
