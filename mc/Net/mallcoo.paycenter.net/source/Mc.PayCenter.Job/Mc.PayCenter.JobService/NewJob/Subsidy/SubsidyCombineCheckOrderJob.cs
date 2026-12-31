using Mc.Mall.Enum;
using Mc.PayCenter.Data.MongoRepositorys.Subsidy;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob.Subsidy
{
    /// <summary>
    /// 拆分支付合单补差检查任务
    /// </summary>
    [DependencyIoc(typeof(SubsidyCombineCheckOrderJob))]
    public class SubsidyCombineCheckOrderJob : JobBase<SubsidyCombineCheckOrderTask>
    {
        readonly ISubsidyCombineCheckOrderTaskRepository _taskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;


        public SubsidyCombineCheckOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<ISubsidyCombineCheckOrderTaskRepository>(_services);
            services = _services;

        }


        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCombineCheckOrderTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SubsidyCombineCheckOrderTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyCombineCheckOrderTask task, CancellationTokenSource token)
        {
            try
            {
                var provider = ObjectFactory.GetInstance<ICombineSubsidyProvider>(services, (int)task.SharingChannel);
                if (provider == null)
                {
                    _log.Error("补差拆分检查任务失败:Id:{0},异常原因:{1}", task.ID, Enum.ResponseCode.ChannelNotSupportFund.Description());
                    task.ErrMsg = Enum.ResponseCode.ChannelNotSupportFund.Description();
                    return true;
                }

                var response = await provider.CheckSubsidyProfitOrderInfo(task);

                if (!response.IsSuccess)
                {
                    task.ErrMsg = response.Message;
                    await IncremTaskCount(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _log.Error("补差拆分检查任务异常:Id:{0},异常原因:{1}", task.ID, ex.Message, ex);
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
        protected override Task UnLockTask(SubsidyCombineCheckOrderTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task<bool> IncremTaskCount(SubsidyCombineCheckOrderTask task)
        {
            try
            {
                task.RetryCount++;

                if (task.Interval <= 0)
                {
                    task.Interval = 1800;
                }
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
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
