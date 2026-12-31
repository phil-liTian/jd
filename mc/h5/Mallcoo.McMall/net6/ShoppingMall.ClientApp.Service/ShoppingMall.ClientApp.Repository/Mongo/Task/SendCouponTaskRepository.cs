using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Task
{
    public class SendCouponTaskRepository : ShoppingMallBaseRepository_Mongo<SendCouponTask, string>
    {
        /// <summary>
        /// 新增一条任务
        /// </summary>
        /// <param name="orderID"></param>
        public void AddTask(long orderID,List<long> pidList)
        {
            SendCouponTask task = new SendCouponTask() {
                OrderID= orderID,
                PIDList= pidList
            };

            base.Insert(task);
        }

    }
}
