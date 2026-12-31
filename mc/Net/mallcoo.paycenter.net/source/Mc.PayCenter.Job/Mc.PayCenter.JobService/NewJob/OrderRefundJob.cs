using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(OrderRefundJob))]
    public class OrderRefundJob : JobBase<RefundTask>
    {
        readonly IRefundOrderRepository _repository;
        readonly IRefundTaskRepository _refundTaskRepository;
        readonly IMcPayProcess _process;

        readonly IDistributedCache distributedCache = null;

        readonly ICacheService _cacheService;
        private PaymentProviderFactory paymentProviderFactory;
        public OrderRefundJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50, interval: 10)
        {
            _repository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _refundTaskRepository = ObjectFactory.GetInstance<IRefundTaskRepository>(_services);
            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            distributedCache = SingleInstance<RedisDistributedCache>.Instance;

            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);

            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }
        protected override Task<RefundTask> GetJobTask(int secons)
        {
            return _refundTaskRepository.GetOneJob(secons);
        }
        protected override Task UnLockTask(RefundTask task)
        {
            task.Locked = false;
            return _refundTaskRepository.InsertOrUpdateAsync(task, false);
        }
        protected override async Task<bool> RunTask(RefundTask task, CancellationTokenSource token)
        {
            var refundOrder = await _repository.GetAsync(task.ID);
            //未找到退款单，或退款单状态不是待退款
            if (refundOrder?.State != RefundState.PreRefund)
            {
                await _refundTaskRepository.Remove(task.ID);
                return true;
            }


            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = $"RefundOrder-{refundOrder.MallId}-{refundOrder.Channel}-{refundOrder.PayOrderId}";
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 3);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                try
                {
                    if (!lockResult.GetLockResult())
                    {
                        return false;
                    }
                    //refundrecord:mallId:channel:paymentOrderId expire：1分钟，
                    string bizId = $"refundrecord:{refundOrder.MallId}:{refundOrder.Channel}:{refundOrder.PayOrderId}";
                    //判断是否存在
                    if (distributedCache.Exist(bizId))
                    {
                        await IncremTaskCountAndExeTime(task, 60);
                        return false;
                    }
                    //做冪等性的接口数据插入,延后任务执行时间
                    distributedCache.Set(bizId, refundOrder.PayOrderId, TimeSpan.FromSeconds(60));

                    var provider = await paymentProviderFactory.GetPayProvider(refundOrder.Channel);
                    //如果此方法返回true，并不表示退款请求成功，而是表示该任务可以终结
                    if (await provider.DoOrderRefund(refundOrder))
                        return true;
                    await IncremTaskCount(task);
                    return false;
                }
                catch (Exception ex)
                {
                    await IncremTaskCount(task);
                    //如果已重试三次，则删除任务
                    if (task.RetryCount >= 3)
                    {
                        string msg = ex.Message;
                        string code = "9999";
                        var mcEx = ex as McPayException;
                        if (mcEx != null)
                        {
                            msg = mcEx.Msg;
                            code = mcEx.Code.ToString();
                        }
                        try
                        {
                            await _process.RefundFailed(refundOrder, code, msg);
                            await _refundTaskRepository.Remove(task);
                        }
                        catch (Exception ex1)
                        {
                            _log.Error(ex1);
                        }
                        _log.Error($"{code},{msg},{ex}");
                        return true;
                    }
                    return false;
                }
            }
        }
        protected override Task RemoveTask(RefundTask task)
        {
            return _refundTaskRepository.Remove(task.ID);
        }
        async Task IncremTaskCount(RefundTask task)
        {
            task.Interval *= 2;
            task.RetryCount++;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            try
            {
                await _refundTaskRepository.InsertOrUpdateAsync(task);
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
        async Task IncremTaskCountAndExeTime(RefundTask task, int seconds)
        {
            task.NextExeTime = DateTime.Now.AddSeconds(seconds);
            try
            {
                await _refundTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

    }
}
