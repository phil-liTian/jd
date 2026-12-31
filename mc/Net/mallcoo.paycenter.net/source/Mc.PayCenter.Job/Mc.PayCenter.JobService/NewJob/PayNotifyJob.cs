using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(PayNotifyJob))]
    public class PayNotifyJob : JobBase<AppNotifyTaskModel>
    {
        readonly IMcPayProcess _payProcess;
        readonly IAppNotifyTaskRepository _repository;
        public PayNotifyJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 200, 50)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _repository = ObjectFactory.GetInstance<IAppNotifyTaskRepository>(_services);
        }

        protected override Task<AppNotifyTaskModel> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneJob(timeOfLock);
        }

        protected override async Task<bool> RunTask(AppNotifyTaskModel task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting || task.NextNotifyTime < DateTime.Now.AddHours(-1))
            {
                await _repository.Remove(task);
                return true;
            }
            var result = await _payProcess.PayNotifyApp(task);
            return result.Code == (int)ResponseCode.Success;
        }
        protected override Task UnLockTask(AppNotifyTaskModel task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
        protected override Task RemoveTask(AppNotifyTaskModel task)
        {
            return _repository.Remove(task.ID);
        }
    }
}
