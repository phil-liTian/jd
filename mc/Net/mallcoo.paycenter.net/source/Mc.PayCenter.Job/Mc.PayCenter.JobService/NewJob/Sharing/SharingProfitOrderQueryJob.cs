using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账结果查询任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitOrderQueryJob))]
    public class SharingProfitOrderQueryJob : JobBase<SharingProfitOrderQueryTask>
    {
        protected readonly ISharingProfitOrderQueryTaskRepository _taskRepository;
        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;
        protected readonly ISharingCombineProfitOrderRepository sharingCombineProfitOrder;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SharingProfitOrderQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 20, 1000, 50)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<ISharingProfitOrderQueryTaskRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            sharingCombineProfitOrder = ObjectFactory.GetInstance<ISharingCombineProfitOrderRepository>(_services);
        }

        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SharingProfitOrderQueryTask> GetJobTask(int timeOfLock)
        {
            return await _taskRepository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task RemoveTask(SharingProfitOrderQueryTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingProfitOrderQueryTask task, CancellationTokenSource token)
        {
            if (task.RetryCount > 10)
            {
                task.ErrMsg = "超过最大重试次数";
                await IncremTaskCount(task);
                return true;
            }

            if (task.SharingChannel > 0)
            {
                //合并支付分账查询场景
                return await CombineRunTask(task);
            }

            var shareOrder = await _sharingProfitOrderRep.GetAsync(task.ShareOrderId);
            if (shareOrder.ShareStatus == Enum.SharingProfitStatus.Finished)
            {
                return true;
            }
            var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,task.Channel);
            try
            {
                return await provider.OrderSharingQuery(task);
            }
            catch (Exception ex)
            {
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                _log.Error($"分账查询任务，ID：{task.ShareOrderId},错误：{ex}");
                return false;
              
            }
        }

        private async Task<bool> CombineRunTask(SharingProfitOrderQueryTask task)
        {
            try
            {
                var provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)task.SharingChannel);
                return await provider.CombineOrderSharingQuery(task);
            }
            catch (Exception ex)
            {
                _log.Error($"合并分账查询任务，ID：{task.ShareOrderId},错误：{ex.Message}", ex);
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                return false;
            }
        }

        /// <summary>
        /// 解锁任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override async Task UnLockTask(SharingProfitOrderQueryTask task)
        {
            task.Locked = false;
            await _taskRepository.InsertOrUpdateAsync(task, false);
        }


      private  async Task IncremTaskCount(SharingProfitOrderQueryTask task)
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
