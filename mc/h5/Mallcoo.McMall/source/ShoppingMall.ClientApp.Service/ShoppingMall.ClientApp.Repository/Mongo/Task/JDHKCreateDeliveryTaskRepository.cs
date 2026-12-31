using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Task
{
    /// <summary>
    /// 京东海库创建发货单任务表 仓储
    /// </summary>
    public class JDHKCreateDeliveryTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKCreateDeliveryTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void Add(long mallID, long orderID)
        {
            JDHKCreateDeliveryTask entity = new JDHKCreateDeliveryTask()
            {
                MallID = mallID,
                OrderID = orderID,
                HandlingStatus = 2,
                ExecuteTime = DateTime.Now.AddHours(2).AddMinutes(5),
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            Insert(entity);
        }
    }
}
