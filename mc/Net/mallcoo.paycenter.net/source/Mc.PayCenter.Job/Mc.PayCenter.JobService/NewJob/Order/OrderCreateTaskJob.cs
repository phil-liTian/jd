using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Order;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    [DependencyIoc(typeof(OrderCreateTaskJob))]
    public class OrderCreateTaskJob : JobBase<OrderCreateTask>
    {
        readonly IOrderCreateTaskRepository _repository;
        readonly IOrderCloseTaskRepository _orderCloseRep;
        public OrderCreateTaskJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 20, 1000, 50)
        {
            _repository = ObjectFactory.GetInstance<IOrderCreateTaskRepository>(_services);
            _orderCloseRep = ObjectFactory.GetInstance<IOrderCloseTaskRepository>(_services);
        }

        protected override async Task<OrderCreateTask> GetJobTask(int timeOfLock)
        {
            return await _repository.GetOneTask(timeOfLock);
        }

        protected override async Task<bool> RunTask(OrderCreateTask task, CancellationTokenSource token)
        {
            return await _orderCloseRep.InsertAsync(new OrderCloseTask(task.OrderId, task.OrderExpireTime));//15ms 10ms
            //return await IncremTaskCount(task);
        }

        protected override Task RemoveTask(OrderCreateTask task)
        {
            return _repository.Remove(task.ID);
        }

        protected override Task UnLockTask(OrderCreateTask task)
        {
            task.Locked = false;
            return _repository.InsertOrUpdateAsync(task, false);
        }
    }
}
