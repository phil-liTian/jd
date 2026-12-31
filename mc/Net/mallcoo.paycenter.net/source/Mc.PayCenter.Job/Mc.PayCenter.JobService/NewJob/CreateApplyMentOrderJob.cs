using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(CreateApplyMentOrderJob))]
    public class CreateApplyMentOrderJob : JobBase<CreateApplyMentOrderTask>
    {
        readonly ICreateApplyMentOrderTaskRepository _repository;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly IShopApplyMentsInfoRepository _applyMentsInfoRepository;
        readonly IWxBusinessService _service;
        public CreateApplyMentOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _repository = ObjectFactory.GetInstance<ICreateApplyMentOrderTaskRepository>(_services);
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _applyMentsInfoRepository= ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _service = ObjectFactory.GetInstance<IWxBusinessService>(_services);
        }

        protected override Task<CreateApplyMentOrderTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneTask(timeOfLock);
        }

        protected override async Task<bool> RunTask(CreateApplyMentOrderTask task, CancellationTokenSource token)
        {
            return await _service.CreateApplyMentOrderAsync(task);
            
        }
        protected override Task RemoveTask(CreateApplyMentOrderTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override Task UnLockTask(CreateApplyMentOrderTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}