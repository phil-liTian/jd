using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Task
{
    public class DistributionCreateTaskRepository : ShoppingMallBaseRepository_Mongo<DistributionCreateTask, string>
    {
        /// <summary>
        /// 新增一条任务
        /// </summary>
        /// <param name="orderID"></param>
        public void AddTask(long orderID)
        {
            DistributionCreateTask task = new DistributionCreateTask() {
                OrderID = orderID
            };

            base.Insert(task);
        }

    }
}
