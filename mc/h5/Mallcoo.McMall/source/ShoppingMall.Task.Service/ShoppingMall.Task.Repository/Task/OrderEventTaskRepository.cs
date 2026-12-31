using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class OrderEventTaskRepository : ShoppingMallBaseRepository_Mongo<OrderEventTask, long>
    {
        /// <summary>
        /// 根据事件类型获取可用数据
        /// </summary>
        /// <param name="orderEventType"></param>
        /// <returns></returns>
        public List<OrderEventTask> GetList() {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var sort = Sort.Ascending(x => x.UpdateTime);
            var project = Projection.Include(x => x.ID).Include(x => x.TargetId).Include(x=>x.MallId).Include(x=>x.OrderEventType);
            return this.GetList(filter:filter,sort:sort,projection: project);
        }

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
