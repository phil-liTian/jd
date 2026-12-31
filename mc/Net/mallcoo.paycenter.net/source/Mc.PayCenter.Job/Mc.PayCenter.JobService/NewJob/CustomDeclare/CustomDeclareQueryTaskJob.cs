using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 报关查询任务
    /// </summary>
    [DependencyIoc(typeof(CustomDeclareQueryTaskJob))]
    public class CustomDeclareQueryTaskJob : JobBase<CustomDeclareQueryTask>
    {

        readonly ICustomDeclareQueryTaskRepository _taskRepository;
        readonly ICustomDeclareOrderRepository _customDeclareOrderRep;

        readonly IPaymentOrderRepository _payOrderRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public CustomDeclareQueryTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<ICustomDeclareQueryTaskRepository>(_services);
            _customDeclareOrderRep= ObjectFactory.GetInstance<ICustomDeclareOrderRepository>(_services);
            _payOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            services = _services;
        }

        protected override async Task<CustomDeclareQueryTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(CustomDeclareQueryTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(CustomDeclareQueryTask task, CancellationTokenSource token)
        {
            var customDeclareOrder = await _customDeclareOrderRep.GetAsync(task.ID);
            if (customDeclareOrder == null || customDeclareOrder.CustomDeclareState == Enum.CustomDeclare.CustomDeclareOrderState.DeclareFail
                || customDeclareOrder.CustomDeclareState == Enum.CustomDeclare.CustomDeclareOrderState.DeclareSuccess)
            {
                return true;
            }
            var provider = ObjectFactory.GetInstance<ICustomDeclareProvider>(services,customDeclareOrder.Channel);
            try
            {
                //取出支付单
                var payOrder = await _payOrderRepository.GetAsync(customDeclareOrder.PayOrderId);
                var queryResult = await provider.QueryCustomDeclare(customDeclareOrder, payOrder);
                await IncremTaskCount(task);
                return queryResult;
            }
            catch (Exception ex)
            {
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                _log.Error($"报单查询任务，ID：{task.ID},错误：{ex}");
                return false;
            }
        }

        protected override Task UnLockTask(CustomDeclareQueryTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        async Task IncremTaskCount(CustomDeclareQueryTask task)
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
