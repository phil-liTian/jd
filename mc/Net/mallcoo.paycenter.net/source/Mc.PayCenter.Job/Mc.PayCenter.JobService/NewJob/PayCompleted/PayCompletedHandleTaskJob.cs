using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 支付完成处理任务
    /// </summary>
    [DependencyIoc(typeof(PayCompletedHandleTaskJob))]
    public class PayCompletedHandleTaskJob : JobBase<PayCompletedHandleTask>
    {
        readonly IPayCompletedHandleTaskRepository _taskRepository;
        readonly IPaymentOrderRepository _orderRepository;
        protected readonly IAppAccountRepository _appAccountRepository;
        protected readonly IUserPayMessageTaskRepository _payMessageTaskRepository;
        private readonly IPayChannelRepository payChannelRepository;

        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;

        readonly IPayCompletedMQTaskRepository _payCompletedMQTaskRep;

        private readonly ICreateFundOverseaOrderTaskRepository createFundOverseaOrderTaskRep;

        public PayCompletedHandleTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,10, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IPayCompletedHandleTaskRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payMessageTaskRepository = ObjectFactory.GetInstance<IUserPayMessageTaskRepository>(_services);
            _payCompletedMQTaskRep = ObjectFactory.GetInstance<IPayCompletedMQTaskRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            createFundOverseaOrderTaskRep= ObjectFactory.GetInstance<ICreateFundOverseaOrderTaskRepository>(_services);
        }

        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<PayCompletedHandleTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(PayCompletedHandleTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(PayCompletedHandleTask task, CancellationTokenSource token)
        {
            if (task != null)
            {

                var payChannelInfo = await payChannelRepository.GetByEnum(task.Channel);

                //支付完成用户通知任务
                await _payMessageTaskRepository.InsertAsync(new UserPayMessageTaskModel
                {
                    PaymentId = task.OrderId,
                    MallId = task.MallId,
                    UserId = task.UserId,
                    Amount = task.Amount,
                    AppType = task.AppType,
                    Channel = payChannelInfo?.DetailName,
                    RetryCount = 0,
                    PaymentContent = task.PaymentContent,
                    PaymentTime = task.PaymentTime,
                    State = NotifyState.Watting,
                    Interval = GlobalConfigContainerUtil.NotifyInterval,
                    NextRemindTime = DateTime.Now,
                    CreateTime = DateTime.Now,
                    OrderUrl = task.OrderUrl,
                });
                //插入支付完成消息订阅
                try
                {
                    await _payCompletedMQTaskRep.InsertAsync(new PayCompletedMQTask
                    {
                        OrderId = task.OrderId,
                        OrderNo = task.OrderNo,
                        UserId = task.UserId,
                        MallId = task.MallId,
                        Channel = task.Channel,
                        Amount = task.Amount,
                        PayTarget = task.AppId,
                        CreateTime = task.CreateTime,
                        PaymentTime = task.PaymentTime,
                        PayBankType = task.PayBankType,
                        BankName = task.BankInfo,
                        NextExeTime = DateTime.Now.AddSeconds(2),
                        RetryCount = 0,
                        Interval = 15
                    });
                }
                catch (Exception ex)
                {
                    _log.Info("发布付款银行消息订阅异常,订单号:{0},异常原因：{1}", task.OrderId, ex.Message);
                }
            }
            return true;
        }


        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(PayCompletedHandleTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
