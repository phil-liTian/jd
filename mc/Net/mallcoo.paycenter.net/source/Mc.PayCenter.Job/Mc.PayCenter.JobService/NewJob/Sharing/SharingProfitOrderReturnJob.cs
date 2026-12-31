using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账回退任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitOrderReturnJob))]
    public class SharingProfitOrderReturnJob : JobBase<SharingProfitReturnTask>
    {
        //分账回退任务
        protected readonly ISharingProfitReturnTaskRepository _taskRepository;
        //分账回退订单
        protected readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRep;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SharingProfitOrderReturnJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 1000, 50)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<ISharingProfitReturnTaskRepository>(_services);
            _sharingProfitReturnOrderRep = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
        }

        protected override Task<SharingProfitReturnTask> GetJobTask(int secons)
        {
            return _taskRepository.GetOneTask(secons);
        }

        protected override Task RemoveTask(SharingProfitReturnTask task)
        {
            return _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingProfitReturnTask task, CancellationTokenSource token)
        {
            try
            {
                if (task.SharingChannel > 0)
                {
                    //合并支付分账退回场景
                    return await CombineRunTask(task);
                }

                var shareReturnOrder= await _sharingProfitReturnOrderRep.GetAsync(task.ID);
                if (shareReturnOrder?.IsCanReturn == false)
                {
                    task.ErrMsg = "等待上一任务回退.";
                    await IncremTaskCount(task);
                    return false;
                }
                //不允许回退列表
                var notAllowReturnList = new ShareProfitReturnStatus[] { ShareProfitReturnStatus.Returned, ShareProfitReturnStatus.Refunding };
                if (notAllowReturnList.Contains(shareReturnOrder.ReturnStatus))
                {
                    await _taskRepository.Remove(task.ID);
                    return true;
                }

                var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,shareReturnOrder.Channel);
                //如果此方法返回true，并不表示退款请求成功，而是表示该任务可以终结
                if (await provider.DoOrderSharingRefund(shareReturnOrder))
                {
                    task.ErrMsg = "回退请求成功,等待退款查询请求";
                    await IncremTaskCount(task);
                    return true;
                }
                task.ErrMsg = "回退请求失败。";
                await IncremTaskCount(task);
                return false;

            }
            catch (Exception ex)
            {
                var mcEx = ex as McPayException;
                if (mcEx != null)
                {
                    task.ErrMsg = mcEx.Msg;
                    if (mcEx.Code == (int)ResponseCode.RetryShareReturning)
                    {
                        task.ErrMsg = "退回失败重试中";
                        await IncreaCompensateTaskCount(task);
                        return false;
                    }
                    else
                    {
                        await IncremTaskCount(task);
                        return false;
                    }
                }
                else
                {
                    task.ErrMsg = ex.Message;
                    await IncremTaskCount(task);
                    _log.Error($"分账回退异常,分账单号：{task.ID},{ex}");
                    return false;
                }
            }
        }

        private async Task<bool> CombineRunTask(SharingProfitReturnTask task)
        {
            var provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)task.SharingChannel);
            var refundResult = await provider.DoOrderCombineSharingRefund(task);
            if (!refundResult.IsSuccess)
            {
                task.ErrMsg = refundResult.Message;
                await IncremTaskCount(task);
                return false;
            }
            return true;
        }

        protected override Task UnLockTask(SharingProfitReturnTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
        /// <summary>
        /// 添加补偿重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreaCompensateTaskCount(SharingProfitReturnTask task)
        {
            try
            {
                task.RetryCount++;

                if (task.RetryCount > 3)
                {
                    task.Interval = 3600 * 6;
                }
                else
                {
                    task.Interval = 3600;
                }            
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        /// <summary>
        /// 添加重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncremTaskCount(SharingProfitReturnTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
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
