using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(RefundMessageJob))]
    public class RefundMessageJob:JobBase<UserRefundMessageTaskModel>
    {
        readonly IMcPayProcess _payProcess;
        readonly IUserRefundMessageTaskRepository _repository;

        public RefundMessageJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 30, 1000, 50)
        {
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _repository = ObjectFactory.GetInstance<IUserRefundMessageTaskRepository>(_services);
        }


        protected override Task<UserRefundMessageTaskModel> GetJobTask(int secons)
        {
            return _repository.GetOneJob(secons);
        }

        protected override async Task<bool> RunTask(UserRefundMessageTaskModel task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting || task.CreateTime < DateTime.Now.AddHours(-1))
            {
                await _repository.Remove(task);
                return true;
            }
            return await _payProcess.UserRefundMessage(task);
        }

        protected override Task UnLockTask(UserRefundMessageTaskModel task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }

        protected override Task RemoveTask(UserRefundMessageTaskModel task)
        {
            return _repository.Remove(task);
        }
    }
}
