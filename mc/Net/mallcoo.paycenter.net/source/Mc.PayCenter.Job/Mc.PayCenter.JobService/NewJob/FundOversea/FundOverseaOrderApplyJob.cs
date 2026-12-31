using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 申请资金出境任务
    /// </summary>
    [DependencyIoc(typeof(FundOverseaOrderApplyJob))]
    public class FundOverseaOrderApplyJob : JobBase<FundOverseaOrderApplyTask>
    {
        private readonly IFundOverseaOrderApplyTaskRepository _taskRepository;

        private readonly IFundOverseaRecordRepository _fundOverseaRecordRep;

        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public FundOverseaOrderApplyJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IFundOverseaOrderApplyTaskRepository>(_services);
            _fundOverseaRecordRep = ObjectFactory.GetInstance<IFundOverseaRecordRepository>(_services);

            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            services = _services;
        }


        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<FundOverseaOrderApplyTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(FundOverseaOrderApplyTask task)
        {
            await _taskRepository.Remove(task.ID);
        }


        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(FundOverseaOrderApplyTask task, CancellationTokenSource token)
        {
            if (task != null)
            {
                try
                {
                    //获取出境申请记录
                    var fundOverseaRecord = await _fundOverseaRecordRep.GetAsync(task.ID);
                    var provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services,fundOverseaRecord.PayChannel);
                    if (provider == null)
                    {
                        task.ErrMsg = ResponseCode.ChannelNotSupportFund.Description();
                        await IncremTaskCount(task);
                        return false;
                    }

                    if(fundOverseaRecord.Status== FundOverseaOrderState.Success || fundOverseaRecord.Status== FundOverseaOrderState.Accept
                        || fundOverseaRecord.Status == FundOverseaOrderState.Fail)
                    {
                        task.ErrMsg = "出境状态错误";
                        await IncremTaskCount(task);
                        return true;
                    }

                    //获取资金出境单
                    var fundOverseaOrder = await _fundOverseaPayOrderRep.GetAsync(fundOverseaRecord.FundOverseaOrderId);
                    var taskResult=  await provider.ApplyFundOversea(fundOverseaOrder, fundOverseaRecord);
                    if (!taskResult)
                    {
                        await IncremTaskCount(task);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _log.Info("申请资金出境异常,订单号:{0},异常原因：{1}", task.ID, ex.Message);
                    _log.Error("申请资金出境异常,订单号:{0},异常原因：{1}", task.ID, ex);
                }
            }
            return true;
        }


        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(FundOverseaOrderApplyTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 增加错误次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task IncremTaskCount(FundOverseaOrderApplyTask task)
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
