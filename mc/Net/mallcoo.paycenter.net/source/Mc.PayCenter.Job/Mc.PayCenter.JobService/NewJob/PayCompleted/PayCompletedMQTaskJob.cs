using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 支付完成消息任务
    /// </summary>
    [DependencyIoc(typeof(PayCompletedMQTaskJob))]
    public class PayCompletedMQTaskJob : JobBase<PayCompletedMQTask>
    {
        readonly IPayCompletedMQTaskRepository _taskRepository;
        public PayCompletedMQTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 20, 1000, 50)
        {
            _taskRepository = ObjectFactory.GetInstance<IPayCompletedMQTaskRepository>(_services);
        }

        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<PayCompletedMQTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(PayCompletedMQTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(PayCompletedMQTask task, CancellationTokenSource token)
        {
            var success = false;
            //判断次数
            if (task.RetryCount > 5)
            {

                task.ErrMsg = "超出重试次数";
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }

            //发布付款银行消息订阅
            try
            {
                PayCompletedMQMessage message = new PayCompletedMQMessage()
                {
                    OrderId = task.OrderId,
                    OrderNo = task.OrderNo,
                    UserId = task.UserId,
                    MallId = task.MallId,
                    Channel = task.Channel,
                    Amount = task.Amount,
                    PayTarget = task.PayTarget,
                    CreateTime = DateTime.Now,
                    PaymentTime = task.PaymentTime,
                    PayBankType = task.PayBankType,
                    BankName = task.BankName
                };
                success = PayMQClient.Instance.MqClient.Publish(message, "paycenter.PayCompleted", "paycenter");
            }
            catch (Exception ex)
            {
                _log.Info("发布付款银行消息订阅异常,订单号:{0},异常原因：{1}", task.OrderId, ex.Message);
            }

            if (!success)
            {
                //失败处理
                task.IncreCount();
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            return success;
        }


        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(PayCompletedMQTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
