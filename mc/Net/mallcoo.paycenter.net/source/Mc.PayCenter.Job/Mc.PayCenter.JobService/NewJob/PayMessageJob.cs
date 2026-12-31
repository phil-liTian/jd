using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(PayMessageJob))]
    public class PayMessageJob:JobBase<UserPayMessageTaskModel>
    {

        readonly IMcPayProcess _payProcess;
        readonly IUserPayMessageTaskRepository _repository;

        public PayMessageJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 1000, 50)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _repository = ObjectFactory.GetInstance<IUserPayMessageTaskRepository>(_services);
        }


        protected override Task<UserPayMessageTaskModel> GetJobTask(int secons)
        {
            return _repository.GetOneJob(secons);
        }

        protected override async Task<bool> RunTask(UserPayMessageTaskModel task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting||task.CreateTime<DateTime.Now.AddHours(-1))
            {
                await _repository.Remove(task);
                return true;
            }
            return  await _payProcess.UserPayMessage(task);
        }

        protected override Task UnLockTask(UserPayMessageTaskModel task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }

        protected override Task RemoveTask(UserPayMessageTaskModel task)
        {
            return _repository.Remove(task);
        }
    }
}
