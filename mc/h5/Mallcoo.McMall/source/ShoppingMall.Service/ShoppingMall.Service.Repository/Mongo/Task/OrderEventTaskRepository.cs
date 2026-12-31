using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class OrderEventTaskRepository : ShoppingMallBaseRepository_Mongo<OrderEventTask, long>
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="targetId"></param>
        /// <param name="orderEventType"></param>
        public void AddTask(long mallId, long targetId, OrderEventType orderEventType)
        {
            var entity = new OrderEventTask();
            entity.MallId = mallId;
            entity.OrderEventType = orderEventType;
            entity.TargetId = targetId;
            this.Insert(entity);
        }
    }
}
