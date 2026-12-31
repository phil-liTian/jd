using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitOrderJob))]
    public class SharingProfitOrderJob : JobBase<SharingProfitOrderTask>
    {
        protected readonly ISharingProfitOrderTaskRepository _sharingOrderTaskRepository;
        protected readonly IPayOrderExtendRepository _orderExtendRepository;
        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        readonly ICacheService _cacheService;
        public SharingProfitOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 1000, 50, 10)
        {
            services = _services;
            _sharingOrderTaskRepository = ObjectFactory.GetInstance<ISharingProfitOrderTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
        }
        /// <summary>
        /// 获取分账任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override Task<SharingProfitOrderTask> GetJobTask(int secons)
        {
            return _sharingOrderTaskRepository.GetOneTask(secons);
        }

        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingProfitOrderTask task, CancellationTokenSource token)
        {
            if (task.SharingChannel > 0)
            {
                //合单支付分账场景
                return await CombineRunTask(task);
            }

            //先查询支付单扩展信息
            var orderExtend = await _orderExtendRepository.GetAsync(task.PaymentOrderId);

            if (orderExtend == null || orderExtend.SharingExtend == null)
            {
                return true;
            }
            //orderExtend.SharingExtend.ShareDataStatus != Enum.ShareDataStatus.DataComplete
            if (!orderExtend.SharingExtend.CanBeginSharing)
            {
                task.ErrMsg = "订单未补差完成或分账基础单未完成准备。";
                await IncremTaskCount(task);
                return false;
            }

            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = $"ShareProfit-{task.Channel}-{task.PaymentOrderId}";
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 3);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                //没有竞争到锁，延迟一分钟再执行分账
                if (!lockResult.GetLockResult())
                {
                    await IncremTaskCountAndExeTime(task, 60);
                    return false;
                }

                var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, task.Channel);

                if (provider == null)
                {
                    task.ErrMsg = ResponseCode.ChannelNotSupportFund.Description();
                    await IncremTaskCount(task);
                    return false;
                }
                try
                {
                    var shareResult = await provider.OrderSharingProfitExcute(task);
                    if (!shareResult)
                    {
                        await IncremTaskCount(task);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    task.ErrMsg = ex.Message;
                    await IncremTaskCount(task);
                    _log.Error($"分账任务，ID：{task.SharingOrderId},错误：{ex}");
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<bool> CombineRunTask(SharingProfitOrderTask task)
        {
            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = $"CombineShareProfit-{task.SharingChannel}-{task.SharingOrderId}";
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 3);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                //没有竞争到锁，延迟一分钟再执行分账
                if (!lockResult.GetLockResult())
                {
                    await IncremTaskCountAndExeTime(task, 60);
                    return false;
                }

                var provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)task.SharingChannel);
                if (provider == null)
                {
                    task.ErrMsg = ResponseCode.ChannelNotSupportFund.Description();
                    await IncremTaskCount(task);
                    return true;
                }
                try
                {
                    var shareResult = await provider.CombineOrderSharingProfitExcute(task);
                    if (!shareResult)
                    {
                        await IncremTaskCount(task);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _log.Error($"合并分账任务，ID：{task.SharingOrderId},错误：{ex.Message}", ex);
                    task.ErrMsg = ex.Message;
                    await IncremTaskCount(task);
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// 解锁分账任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task UnLockTask(SharingProfitOrderTask task)
        {
            task.Locked = false;
            await _sharingOrderTaskRepository.InsertOrUpdateAsync(task, false);
        }
        /// <summary>
        /// 删除分账任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task RemoveTask(SharingProfitOrderTask task)
        {
            await _sharingOrderTaskRepository.Remove(task.ID);
        }

        async Task IncremTaskCount(SharingProfitOrderTask task)
        {
            try
            {
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddDays(1).Date.AddHours(8);
                task.UpdateTime = DateTime.Now;
                await _sharingOrderTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        /// <summary>
        /// 增加重试次数以及执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        async Task IncremTaskCountAndExeTime(SharingProfitOrderTask task, int seconds)
        {
            task.RetryCount++;
            task.NextExeTime = DateTime.Now.AddSeconds(seconds);
            try
            {
                await _sharingOrderTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
