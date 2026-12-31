using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 进件状态变更通知任务
    /// </summary>
    [DependencyIoc(typeof(ApplyMentStateChangeNotifyJob))]
    public class ApplyMentStateChangeNotifyJob : JobBase<ApplyMentStateChangeNotifyTask>
    {

        readonly IApplyMentStateChangeNotifyTaskRepository _taskRepository;

        readonly Log _log;

        private IShopAccountRepository _shopAccountRepository;

        public ApplyMentStateChangeNotifyJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10,waitMills: 1000, timeOfLock: 50)
        {
            _taskRepository = ObjectFactory.GetInstance<IApplyMentStateChangeNotifyTaskRepository>(_services);

            _log = new Log(nameof(ApplyMentStateChangeNotifyJob));

            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
        }

        protected override Task<ApplyMentStateChangeNotifyTask> GetJobTask(int timeOfLock)
        {
            return _taskRepository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 运行Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(ApplyMentStateChangeNotifyTask task, CancellationTokenSource token)
        {
            var success = false;
            //判断次数
            if (task.RetryCount > 3)
            {
                task.ErrMsg += "，超出重试次数";
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }

            var shopAccount = await _shopAccountRepository.GetAccountByShopId(task.MchId, task.ShopId);
            if (shopAccount == null || shopAccount.AccountType != Enum.MerchantAccountType.Shop || shopAccount.ShopID <= 0)
            {
                return true;
            }

            //发布进件状态变更通知消息订阅
            try
            {
                ApplyMentStateChangeNotify message = new ApplyMentStateChangeNotify()
                {
                    MallId = task.MallId,
                    Channel = task.PayChannel,
                    ShopID = shopAccount.ShopID
                };
                success = PayMQClient.Instance.MqClient.Publish(message, "paycenter.applymentStateChange", "pay.applyment.statechange.notify");
            }
            catch (Exception ex)
            {
                _log.Error("发布进件状态变更通知消息订阅异常,支付中心账号Id:{0},异常原因：{1}", task.MchId, ex.Message);
            }

            if (!success)
            {
                //失败处理
                task.IncreCount();
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            return success;


        }
        protected override Task RemoveTask(ApplyMentStateChangeNotifyTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(ApplyMentStateChangeNotifyTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
