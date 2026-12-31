using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 线下消费添加消息队列
    /// </summary>
    [DependencyIoc(typeof(OffLineConsumeMQTaskJob))]
    public class OffLineConsumeMQTaskJob : JobBase<OffLineConsumeMQTask>
    {
        readonly IOffLineConsumeMQTaskRepository _taskRepository;
        public OffLineConsumeMQTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 1000, 50)
        {
            _taskRepository = ObjectFactory.GetInstance<IOffLineConsumeMQTaskRepository>(_services);
        }

        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<OffLineConsumeMQTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(OffLineConsumeMQTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(OffLineConsumeMQTask task, CancellationTokenSource token)
        {
            var success = false;
            //判断次数
            if (task.RetryCount > 5)
            {

                task.ErrMsg = "超出重试次数";
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }

            //线下消费消息订阅
            try
            {
                OffLineConsumeMQMessage message = new OffLineConsumeMQMessage()
                {
                    PayChannel = task.PayChannel,
                    PlatformType = task.PlatformType,
                    UserId = task.UserId,
                    MallId = task.MallId,
                    ChannelMallId = task?.ChannelMallId,
                    Amount = task.Amount,
                    ChannelUserId = task.ChannelUserId,
                    ChannelShopId = task?.ChannelShopId,
                    ShopId = task.ShopId,
                    TradeTime = task?.TradeTime,
                    TradeNo = task.TradeNo,
                    TradeType = task.TradeType,
                    RefundAmount = task.RefundAmount,
                    RefundTradeNo = task?.RefundTradeNo,
                    RefundTime = task?.RefundTime
                };
                success = PayMQClient.Instance.MqClient.Publish(message, "paycenter.OfflineConsume", "paycenter");
            }
            catch (Exception ex)
            {
                _log.Info("线下消费消息订阅异常,交易单号:{0},交易类型{1},异常原因：{2}", task.TradeNo, task.TradeType, ex.Message);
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
        protected override Task UnLockTask(OffLineConsumeMQTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
