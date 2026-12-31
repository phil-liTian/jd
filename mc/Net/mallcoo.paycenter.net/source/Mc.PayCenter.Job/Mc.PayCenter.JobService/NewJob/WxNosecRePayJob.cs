using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 微信免密支付重试任务
    /// </summary>
    [DependencyIoc(typeof(WxNosecRePayJob))]
    public class WxNosecRePayJob:JobBase<WxNosecRePayTask>
    {
        private readonly IWxNosecRePayTaskRepository _taskRepository;
        private readonly IPayErrorLogRepository _logRepository;
        private readonly IPaymentOrderService _payService;
        private readonly IPaymentOrderRepository _orderRepository;
        private readonly IPayOrderExtendRepository _orderExtendRepository;

        public WxNosecRePayJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 20,1000,30)
        {
            _taskRepository = ObjectFactory.GetInstance<IWxNosecRePayTaskRepository>(_services);
            _logRepository = ObjectFactory.GetInstance<IPayErrorLogRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _payService = ObjectFactory.GetInstance<IPaymentOrderService>(_services);
        }

        protected override Task<WxNosecRePayTask> GetJobTask(int secons)
        {
            return _taskRepository.GetOne(secons);
        }

        protected override async Task<bool> RunTask(WxNosecRePayTask task, CancellationTokenSource token)
        {
            if (task?.Channel != (int)PayChannel.WxPointNoSec && task?.Channel != (int)PayChannel.WxNoSec)
            {
                return true;
            }
            bool nosecResult = false;
            var order = await _orderRepository.GetAsync(task.PayOrderId);
            if (order?.PayState == PayState.NoSecAccept||order?.PayState==PayState.NoSecFail||order?.PayState==PayState.Success)
                return true;
            var orderExt = await _orderExtendRepository.GetAsync(order.Id);
            task.RetryCount++;
            task.Interval = task.Interval * task.RetryCount;
            if (task.RetryCount > 3)
            {
                order.PayState = PayState.NoSecFail;
                order.UpdateTime=DateTime.Now;
                if (await _orderRepository.UpdateAsync(order))
                {
                    //记录异常订单
                    var log = PayErrorLog.FromOrder(order, task.Channel, orderExt?.ReferOrderId, "重新代扣请求失败3次");
                    await _logRepository.InsertAsync(log);
                    return true;
                }
                return false;
            }
            var response = await _payService.GetPayParams(new PayRequest
            {
                OrderNo = task.PayOrderId,Channel = task.Channel
            });
            if (task.Channel == (int)PayChannel.WxNoSec)
            {
                nosecResult = response.WxNoSec.Success;
            }
            else if (task.Channel == (int)PayChannel.WxPointNoSec)
            {
                nosecResult = response.WxPointNoSec.Success;
            }
            await _taskRepository.InsertOrUpdateAsync(task);
            return nosecResult;
        }

        protected override Task UnLockTask(WxNosecRePayTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task,false);
        }

        protected override Task RemoveTask(WxNosecRePayTask task)
        {
            return _taskRepository.Remove(task);
        }
    }
}
