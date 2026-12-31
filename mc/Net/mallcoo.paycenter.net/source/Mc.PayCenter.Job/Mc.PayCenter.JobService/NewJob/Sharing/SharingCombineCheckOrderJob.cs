using Mc.Mall.Enum;
using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob.Sharing
{
    /// <summary>
    /// 拆分支付合单分账检查业务
    /// </summary>
    [DependencyIoc(typeof(SharingCombineCheckOrderJob))]
    public class SharingCombineCheckOrderJob : JobBase<SharingCombineCheckOrderTask>
    {
        readonly ISharingCombineCheckOrderTaskRepository _taskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public SharingCombineCheckOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<ISharingCombineCheckOrderTaskRepository>(_services);
            services = _services;

        }


        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SharingCombineCheckOrderTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SharingCombineCheckOrderTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingCombineCheckOrderTask task, CancellationTokenSource token)
        {
            try
            {
                var provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)task.SharingChannel);
                if (provider == null)
                {
                    _log.Error("分账拆分检查任务失败:Id:{0},异常原因:{1}", task.ID, Enum.ResponseCode.ChannelNotSupportFund.Description());
                    task.ErrMsg = Enum.ResponseCode.ChannelNotSupportFund.Description();
                    return true;
                }

                var response = await provider.CheckSharingProfitOrderInfo(task);

                if (!response.IsSuccess)
                {
                    task.ErrMsg = response.Message;
                    await IncremTaskCount(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _log.Error("分账拆分检查任务异常:Id:{0},异常原因:{1}", task.ID , ex.Message, ex);
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(SharingCombineCheckOrderTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task<bool> IncremTaskCount(SharingCombineCheckOrderTask task)
        {
            try
            {
                if (task.Interval <= 0)
                {
                    task.Interval = 5;
                }
                task.Interval *= 2;
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                if (task.Interval >= 3600)
                {
                    task.Interval = 3600;
                }
                await _taskRepository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
