using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{

    [DependencyIoc(typeof(ConsumeBonusJob))]
    public class ConsumeBonusJob:JobBase<ConsumeBonusTask>
    {
        readonly IConsumeBonusTaskRepository _repository;
        readonly IPaPayOffLineService _service;
        public ConsumeBonusJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000,timeOfLock:50)
        {
            _repository = ObjectFactory.GetInstance<IConsumeBonusTaskRepository>(_services);
            _service = ObjectFactory.GetInstance<IPaPayOffLineService>(_services);
        }

        protected override Task<ConsumeBonusTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneJob(timeOfLock);
        }

        protected override async Task<bool> RunTask(ConsumeBonusTask task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting)
            {
                await _repository.Remove(task);
                return true;
            }
           return await _service.GetConsumeBonus(task);
            
        }
        protected override Task UnLockTask(ConsumeBonusTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }

        protected override Task RemoveTask(ConsumeBonusTask task)
        {
            return _repository.Remove(task.ID);
        }

    }
}
