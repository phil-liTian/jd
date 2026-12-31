using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 线下消费积分任务
    /// </summary>
    [DependencyIoc(typeof(OffLineConsumeBonusTaskJob))]
    public class OffLineConsumeBonusTaskJob : JobBase<OffLineConsumeBonusTask>
    {
        readonly IOffLineConsumeService _service;

        readonly IOffLineConsumeBonusTaskRepository _offLineConsumeBonusTaskRep;

        public OffLineConsumeBonusTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _service= ObjectFactory.GetInstance<IOffLineConsumeService>(_services);
            _offLineConsumeBonusTaskRep = ObjectFactory.GetInstance<IOffLineConsumeBonusTaskRepository>(_services);
        }


        protected override Task<OffLineConsumeBonusTask> GetJobTask(int timeOfLock)
        {
            return _offLineConsumeBonusTaskRep.GetOneJob(timeOfLock);
        }

        protected override async Task<bool> RunTask(OffLineConsumeBonusTask task, CancellationTokenSource token)
        {
            if (task.State != NotifyState.Watting)
            {
                await _offLineConsumeBonusTaskRep.Remove(task);
                return true;
            }
            return await _service.GetOffLineConsumeBonus(task);

        }
        protected override Task UnLockTask(OffLineConsumeBonusTask task)
        {
            task.Locked = false;
            return _offLineConsumeBonusTaskRep.InsertOrUpdateAsync(task, false);
        }

        protected override Task RemoveTask(OffLineConsumeBonusTask task)
        {
            return _offLineConsumeBonusTaskRep.Remove(task.ID);
        }
    }
}
