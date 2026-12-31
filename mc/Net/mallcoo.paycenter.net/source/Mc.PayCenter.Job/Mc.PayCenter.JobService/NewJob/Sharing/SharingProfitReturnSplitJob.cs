using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账退回拆分任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitReturnSplitJob))]
    public class SharingProfitReturnSplitJob : JobBase<SharingReturnSplitTask>
    {
      protected readonly ISharingReturnSplitTaskRepository _taskRepository;
        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;

        protected readonly IRefundOrderRepository _refundOrderRepository;

        readonly IMcPayProcess _process;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public SharingProfitReturnSplitJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 1000, 50)
        {
            _taskRepository = ObjectFactory.GetInstance<ISharingReturnSplitTaskRepository>(_services);
            _sharingProfitOrderRep= ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);

            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            services = _services;
        }


        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SharingReturnSplitTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }
        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task RemoveTask(SharingReturnSplitTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingReturnSplitTask task, CancellationTokenSource token)
        {


            var refundOrder = await _refundOrderRepository.GetAsync(task.ID);

            ////未找到退款单，或退款单状态不是待退款
            //if ( refundOrder?.State != RefundState.PreRefund)
            //{
            //    task.ErrMsg += "未找到退款单，或退款单状态不是待退款";
            //    await IncremTaskCount(task);
            //    return true;
            //}
            try
            {
                if (refundOrder.SharingChannel > 0) 
                {
                    var combineProvider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)refundOrder.SharingChannel);
                    var combineResult = await combineProvider.CreateCombineSharingReturnOrderInfo(refundOrder);
                    if (!combineResult.IsSuccess)
                    {
                        task.ErrMsg = combineResult.Message;
                        await IncremTaskCount(task);
                        return false;
                    }
                    return true;
                }

                var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,refundOrder.Channel);

                var  result = await provider.CreateSharingProfitReturnOrderInfo(refundOrder);
                if (result.IsSuccess)
                {
                    return true;
                }
                task.ErrMsg = result.Message;
                await IncremTaskCount(task);
                return false;
            }
            catch (Exception ex) 
            {

                if (task.RetryCount >= 1)
                {
                    string msg = ex.Message;
                    string code = "9999";

                    var mcEx = ex as McPayException;
                    if (mcEx != null)
                    {
                        msg = mcEx.Msg;
                        code = mcEx.Code.ToString();
                    }
                    _log.Error($"{code},{msg},{ex}");
                    await IncremTaskCount(task);
                    return true;
                }
                return false;
            }
        }
        /// <summary>
        /// 解锁任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task UnLockTask(SharingReturnSplitTask task)
        {
            task.Locked = false;
            await _taskRepository.InsertOrUpdateAsync(task, false);
        }

        private async Task IncremTaskCount(SharingReturnSplitTask task)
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
