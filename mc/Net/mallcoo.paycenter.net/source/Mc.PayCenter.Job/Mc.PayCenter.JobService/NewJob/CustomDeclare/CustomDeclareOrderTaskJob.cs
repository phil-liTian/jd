using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob.CustomDeclare
{

    [DependencyIoc(typeof(CustomDeclareOrderTaskJob))]
    public class CustomDeclareOrderTaskJob : JobBase<CustomDeclareOrderTask>
    {
        readonly ICustomDeclareOrderTaskRepository _taskRepository;
        readonly ICustomDeclareOrderRepository _customDeclareOrderRep;

        readonly IPaymentOrderRepository _payOrderRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public CustomDeclareOrderTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 200, 20)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<ICustomDeclareOrderTaskRepository>(_services);
            _customDeclareOrderRep = ObjectFactory.GetInstance<ICustomDeclareOrderRepository>(_services);

            _payOrderRepository= ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        protected override async Task<CustomDeclareOrderTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(CustomDeclareOrderTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(CustomDeclareOrderTask task, CancellationTokenSource token)
        {
            var customDeclareOrder = await _customDeclareOrderRep.GetAsync(task.CustomDeclareOrderId);
            if (customDeclareOrder == null || customDeclareOrder.CustomDeclareState == Enum.CustomDeclare.CustomDeclareOrderState.Declaring
                || customDeclareOrder.CustomDeclareState == Enum.CustomDeclare.CustomDeclareOrderState.DeclareSuccess)
            {
                return true;
            }
            try
            {
                //取出支付单
                var payOrder = await _payOrderRepository.GetAsync(customDeclareOrder.PayOrderId);
                var provider = ObjectFactory.GetInstance<ICustomDeclareProvider>(services,customDeclareOrder.Channel);
                if (provider == null)
                {
                    task.ErrMsg = ResponseCode.ChannelNotSupportFund.Description();
                    await IncremTaskCount(task);
                    return true;
                }
                var queryResult = await provider.OrderCustomDeclare(customDeclareOrder,payOrder);
                await IncremTaskCount(task);
                return queryResult;
            }
            catch (Exception ex)
            {
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                _log.Error($"报单单任务，ID：{task.ID},错误：{ex}");
                return false;
            }
        }

        protected override Task UnLockTask(CustomDeclareOrderTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        async Task IncremTaskCount(CustomDeclareOrderTask task)
        {
            try
            {
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
