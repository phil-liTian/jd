using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    public class CombineOrderCloseJob : DistributeJob
    {
        readonly ICombineOrderCloseTaskRepository _repository;
        readonly IPaymentOrderRepository _orderRep;
        readonly ITaskHistoryRepository _historyRep;
        readonly ICombineOrderRepository _combineOrderRep;

        static bool _running;
        int limit = 10;
        Log _log;

        public CombineOrderCloseJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<ICombineOrderCloseTaskRepository>(_services);
            _orderRep = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _historyRep = ObjectFactory.GetInstance<ITaskHistoryRepository>(_services);
            _combineOrderRep = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _log = new Log("CombineOrderCloseJob");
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
                    CombinePaymentOrder combineOrder;
                    foreach (var task in tasks)
                    {
                        combineOrder = new CombinePaymentOrder();
                        combineOrder = await _combineOrderRep.GetByOrderNo(task.ID);

                        //支付单状态为关闭或支付成功，直接删除任务
                        if (combineOrder.PayState == PayState.Closed || combineOrder.PayState == PayState.Success)
                        {
                            await RemoveTaskAndHistory(combineOrder.Id, $"combineOrder already {combineOrder.PayState}");
                        }
                        else
                        {
                            if (combineOrder.ExpireTime < DateTime.Now)
                            {
                                combineOrder.PayState = PayState.Closed;
                                combineOrder.UpdateTime = DateTime.Now;

                                //关闭合单
                                await _combineOrderRep.UpdateAsync(combineOrder);
                                //关闭支付单
                                foreach (var order in combineOrder.PaymentOrderList)
                                {
                                    order.PayState = PayState.Closed;
                                    order.UpdateTime = DateTime.Now;
                                    await _orderRep.UpdateAsync(order);
                                }
                                await RemoveTaskAndHistory(combineOrder.Id, "combineOrder close done");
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

        private async Task RemoveTaskAndHistory(string taskId, string msg)
        {
            await _repository.Remove(taskId);
            var history = new TaskHistory
            {
                CreateTime = DateTime.Now,
                SearchKey = taskId,
                TaskType = nameof(CombineOrderCloseTask),
                TaskString = msg,
            };
            await _historyRep.InsertAsync(history);
        }
    }
}
