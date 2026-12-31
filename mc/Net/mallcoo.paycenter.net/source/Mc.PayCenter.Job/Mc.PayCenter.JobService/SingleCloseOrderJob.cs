using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.PayCenter.JobService
{
    public class SingleCloseOrderJob : DistributeJob
    {
        readonly IOrderCloseTaskRepository _repository;
        readonly IPaymentOrderRepository _orderRep;
        readonly ITaskHistoryRepository _historyRep;
        static bool _running;
        int limit = 100;
        Log _log;
        public SingleCloseOrderJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCloseTaskRepository>(); 
            _orderRep =GlobalAppContext.ServiceProvider.GetRequiredService<IPaymentOrderRepository>();
            _historyRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITaskHistoryRepository>();
            _log = new Log("SingleCloseOrderJob");
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var tasks = await _repository.GetTask(limit, "");
                if (tasks.Count > 0)
                {
                    var orders = await _orderRep.GetOrdersByNo(tasks.Select(c => c.ID).ToList());
                    foreach (var order in orders)
                    {
                        //支付单状态为关闭或支付成功，直接删除任务
                        if (order.PayState == PayState.Closed || order.PayState == PayState.Success)
                        {
                            await RemoveTaskAndHistory(order.Id, $"order already {order.PayState}");
                        }
                        else
                        {
                            if (order.ExpireTime < DateTime.Now)
                            {
                                order.PayState=PayState.Closed;
                                order.UpdateTime = DateTime.Now;
                                if (await _orderRep.UpdateAsync(order))
                                {
                                    await RemoveTaskAndHistory(order.Id, "order close done");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }

        }

        private async Task RemoveTaskAndHistory(string taskId,string msg)
        {
            await _repository.Remove(taskId);
            var history = new TaskHistory
            {
                CreateTime = DateTime.Now,
                SearchKey = taskId,
                TaskType = nameof(OrderCloseTask),
                TaskString = msg,
            };
            await _historyRep.InsertAsync(history);
        }
    }
}
