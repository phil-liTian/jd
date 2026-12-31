using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 完结分账检查任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitFinishCheckTaskJob))]
    public class SharingProfitFinishCheckTaskJob : JobBase<SharingProfitFinishCheckTask>
    {
        readonly ISharingProfitFinishCheckTaskRepository _taskRepository;

        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;

        protected readonly IPayOrderExtendRepository _OrderExtendRepository;

        public SharingProfitFinishCheckTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<ISharingProfitFinishCheckTaskRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _OrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
        }
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override Task<SharingProfitFinishCheckTask> GetJobTask(int secons)
        {
            return _taskRepository.GetOneTask(secons);
        }
        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task RemoveTask(SharingProfitFinishCheckTask task)
        {
            return _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingProfitFinishCheckTask task, CancellationTokenSource token)
        {
            try
            {
                //UNDO  非微信商圈收付通，直接删除，这里逻辑后续需要重新调整，先这样写
                if (task.Channel > 0 && task.Channel != (int)PayChannel.WxBusinessCirclePay)
                {
                    return true;
                }

                //获取分账单组合
                var orderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderId(task.PayOrderId);

                if (orderlist == null || orderlist.Count <= 0)
                {
                    task.ErrMsg = "分账单为空。";
                    await IncremTaskCount(task);
                    return true;
                }
                var notFinishStateList = new SharingProfitStatus[] { SharingProfitStatus.None, SharingProfitStatus.Failed, SharingProfitStatus.Sharing, SharingProfitStatus.WaitShare,SharingProfitStatus.AutoRetry };
                //分账结果
                bool shareResult = orderlist.Where(p => notFinishStateList.Contains(p.ShareStatus)).Count() <= 0;
                if (shareResult)
                {
                    //将订单修改为可以进行完结
                    await _OrderExtendRepository.CanFinishSharing(task.PayOrderId);
                }

                task.ErrMsg = $"检查结果为:{shareResult}";
                await IncremTaskCount(task);
                return shareResult;
            }
            catch (Exception ex)
            {
                task.ErrMsg = $"检查结果为:{ex.Message}";
                await IncremTaskCount(task);
                _log.Error($"检查分账任务，ID：{task.PayOrderId},错误：{ex}");
                return false;
            }
        }
        /// <summary>
        /// 解锁任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(SharingProfitFinishCheckTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 增加重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncremTaskCount(SharingProfitFinishCheckTask task)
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
