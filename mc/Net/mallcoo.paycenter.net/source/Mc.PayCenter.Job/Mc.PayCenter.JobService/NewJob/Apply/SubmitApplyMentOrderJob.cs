using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 提交进件工单任务
    /// </summary>
    [DependencyIoc(typeof(SubmitApplyMentOrderJob))]
    public class SubmitApplyMentOrderJob : JobBase<SubmitApplyMentOrderTask>
    {
        readonly ISubmitApplyMentOrderTaskRepository _repository;

        readonly IApplyBusinessService _applyBusinessService;

        readonly Log _log;

        public SubmitApplyMentOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _repository = ObjectFactory.GetInstance<ISubmitApplyMentOrderTaskRepository>(_services);
            _applyBusinessService = ObjectFactory.GetInstance<IApplyBusinessService>(_services);

            _log = new Log(nameof(SubmitApplyMentOrderJob));
        }

        protected override Task<SubmitApplyMentOrderTask> GetJobTask(int timeOfLock)
        {
            return _repository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 运行Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubmitApplyMentOrderTask task, CancellationTokenSource token)
        {
            //return await _service.CreateApplyMentOrderAsync(task);
            try
            {
               var result=  await _applyBusinessService.SubmitApplyMentOrderAsync(task);

                return result;
            }
            catch (Exception ex)
            {
                _log.Info("进件提交异常：AccountId:{0},异常:{1}", task.ShopAccountId, ex);
                return true;
            }
        }
        protected override Task RemoveTask(SubmitApplyMentOrderTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override Task UnLockTask(SubmitApplyMentOrderTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}
