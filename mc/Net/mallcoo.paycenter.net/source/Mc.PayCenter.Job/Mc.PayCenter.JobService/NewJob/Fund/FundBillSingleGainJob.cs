using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 资金账单获取任务
    /// </summary>
    [DependencyIoc(typeof(FundBillSingleGainJob))]
    public class FundBillSingleGainJob : JobBase<FundBillSingleGainTask>
    {

        readonly IFundBillSingleGainTaskRepository _taskRepository;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public FundBillSingleGainJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 5, 1000, 50)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<IFundBillSingleGainTaskRepository>(_services);
        }

        protected override Task<FundBillSingleGainTask> GetJobTask(int secons)
        {
            return _taskRepository.GetOneTask(secons);
        }

        protected override Task RemoveTask(FundBillSingleGainTask task)
        {
            return _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(FundBillSingleGainTask task, CancellationTokenSource token)
        {
            try
            {
                var provider = ObjectFactory.GetInstance<IBillProvider>(services,task.Channel);
                if (provider == null)
                {
                    return true;
                }

                var result = await provider.ChannelMerchantBillDownLoad(task.BillDate, task.Channel, task.SPMchId, task.MchNo);

            }
            catch (Exception ex)
            {

                _log.Error("资金账单单次获取任务异常,账单日期:{0},渠道:{1},服务商账号Id:{2},服务商商户号:{3},异常原因:{4}", task.BillDate, task.Channel, task.SPMchId, task.MchNo, ex);
            }
            return true;
        }

        protected override Task UnLockTask(FundBillSingleGainTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
