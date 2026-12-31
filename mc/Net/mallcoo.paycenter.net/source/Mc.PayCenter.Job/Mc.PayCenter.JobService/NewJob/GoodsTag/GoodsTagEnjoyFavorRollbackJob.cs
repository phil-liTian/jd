using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.GoodsTag;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(GoodsTagEnjoyFavorRollbackJob))]
    public class GoodsTagEnjoyFavorRollbackJob : JobBase<GoodsTagEnjoyFavorRollbackTask>
    {
        readonly IGoodsTagEnjoyFavorRollbackTaskRepository _taskRepository;
        readonly IPaymentOrderRepository _orderRepository;
        readonly IPayOrderExtendRepository _orderExtendRepository;

        readonly IRefundOrderRepository _refundOrderRepository;

        readonly IDistributedCache distributedCache;
        public GoodsTagEnjoyFavorRollbackJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGoodsTagEnjoyFavorRollbackTaskRepository>();
            _orderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IPaymentOrderRepository>();
            _orderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IPayOrderExtendRepository>();
            _refundOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundOrderRepository>();
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        }


        protected override async Task<GoodsTagEnjoyFavorRollbackTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(GoodsTagEnjoyFavorRollbackTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(GoodsTagEnjoyFavorRollbackTask task, CancellationTokenSource token)
        {

            if (string.IsNullOrEmpty(task.PaymentOrderId) && string.IsNullOrEmpty(task.RefundOrderId))
            {
                return true;
            }

            var dOrder = await _orderRepository.GetAsync(task.PaymentOrderId);
            if (dOrder == null || dOrder.PayState != Enum.PayState.Success && dOrder.PayState != Enum.PayState.Closed)
            {
                return false;
            }

            //先查询支付单扩展信息
            var orderExtend = await _orderExtendRepository.GetAsync(task.PaymentOrderId);

            if (orderExtend.GoodsTagExtend==null || orderExtend.GoodsTagExtend.GoodsTagConfigId <= 0)
            {
                return true;
            }

            if (task.Type == Enum.GoodsTagRollbackType.OrderClosed)
            {
                if (dOrder.PayState == Enum.PayState.Success)
                {
                    if (orderExtend.UsedFavourStatus == Enum.UsedFavourStatus.Reduced)
                    {
                        await IncremTaskCount(task);
                        return false;
                    }

                    if (orderExtend.GoodsTagExtend.Guid != null)
                    {
                        //如果优惠已经使用，并且Guid相同，表示使用了一个，则不需要回滚，直接结束
                        if (orderExtend.UsedFavourStatus == Enum.UsedFavourStatus.Used && orderExtend.GoodsTagExtend.Guid == task.ID)
                        {
                            return true;
                        }
                    }
                }
                long count = await distributedCache.HashDecrementAsync(GetEnjoyFavorCacheKey(orderExtend.GoodsTagExtend.GoodsTagConfigId), dOrder.UserId.ToString(), 1);
                if (count <= 0)
                {
                    distributedCache.HashDelete(GetEnjoyFavorCacheKey(orderExtend.GoodsTagExtend.GoodsTagConfigId), dOrder.UserId.ToString());
                }
                return true;
            }
            else
            {

                if (orderExtend.UsedFavourStatus != Enum.UsedFavourStatus.Used)
                {
                    return true;
                }
                //可退金额大于0，不是全额退款，直接结束
                if (dOrder.RefundableAmonut > 0)
                {
                    return true;
                }
                //退款
                var refundOrder = await _refundOrderRepository.GetAsync(task.RefundOrderId);

                if (refundOrder.State != Enum.RefundState.Refunded)
                {
                    await IncremTaskCount(task);
                    return false;
                }
                //退款时，超时支付，直接结束，已经在订单关闭里回滚过了
                if (dOrder.PayState == Enum.PayState.Closed)
                {
                    return true;
                }
                var refundOrderList = await _refundOrderRepository.GetRefundOrderByOrderNo(dOrder.Id, dOrder.MallId);
                if (refundOrderList.Where(p => p.State == Enum.RefundState.Refunded).Sum(x => x.RefundAmount) == dOrder.Amount)
                {
                    long count = await distributedCache.HashDecrementAsync(GetEnjoyFavorCacheKey(orderExtend.GoodsTagExtend.GoodsTagConfigId), dOrder.UserId.ToString(), 1);
                    if (count <= 0)
                    {
                        distributedCache.HashDelete(GetEnjoyFavorCacheKey(orderExtend.GoodsTagExtend.GoodsTagConfigId), dOrder.UserId.ToString());
                    }
                    return true;
                }
                return true;
            }
        }

        protected override async Task UnLockTask(GoodsTagEnjoyFavorRollbackTask task)
        {
            task.Locked = false;
            await _taskRepository.InsertOrUpdateAsync(task, false);
        }

        private string GetEnjoyFavorCacheKey(long configId)
        {
            return "pay:goodstag:configId_" + configId;
        }

        async Task IncremTaskCount(GoodsTagEnjoyFavorRollbackTask task)
        {
            try
            {
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(5);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
