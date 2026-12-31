using MongoDB.Driver;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.OrderEvent.Service;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent
{
    public class OrderEventService
    {
        #region GetInstance
        private static Lazy<OrderEventService> _lazy = new Lazy<OrderEventService>(() => { return new OrderEventService(); });
        public static OrderEventService GetInstance => _lazy.Value;
        private OrderEventService() { }
        #endregion

        #region 仓储
        private static OrderEventTaskRepository rep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        private static INJOYOrderPaidTaskRepository iNJOYOrderPaidTaskRep=> RepositoryContainer.Resolve<INJOYOrderPaidTaskRepository>();
        #endregion

        public void Job()
        {
            var tasks = GetTaskList();
            foreach (var task in tasks)
            {
                if (task.OrderEventType == Enum.OrderEventType.Paid)
                {
                    OrderPaidToMQService.GetInstance.Publish(task);
                    iNJOYOrderPaidTaskRep.Insert(new INJOYOrderPaidTask(task.MallId, task.TargetId));
                }
            }

        }

        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <returns></returns>
        private List<OrderEventTask> GetTaskList()
        {
            return rep.GetList();
        }



    }
}
