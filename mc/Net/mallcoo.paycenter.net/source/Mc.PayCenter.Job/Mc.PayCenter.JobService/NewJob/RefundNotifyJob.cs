using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(RefundNotifyJob))]
    public class RefundNotifyJob:JobBase<AppRefundNotifyTaskModel>
    {
        readonly IAppRefundNotifyTaskRepository _repository;
        readonly IMcPayProcess _payProcess;

        public RefundNotifyJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _repository = ObjectFactory.GetInstance<IAppRefundNotifyTaskRepository>(_services);
        }
        protected override Task<AppRefundNotifyTaskModel> GetJobTask(int secons)
        {
            return _repository.GetOneJob(secons);
        }

        protected override async Task<bool> RunTask(AppRefundNotifyTaskModel task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting||task.CreateTime< DateTime.Now.AddHours(-1))
            {
                await _repository.Remove(task);
                return true;
            }
            return await _payProcess.RefundNotifyApp(task);
        }
        protected override Task UnLockTask(AppRefundNotifyTaskModel task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
        protected override Task RemoveTask(AppRefundNotifyTaskModel task)
        {
            return _repository.Remove(task.ID);
        }
    }
}
