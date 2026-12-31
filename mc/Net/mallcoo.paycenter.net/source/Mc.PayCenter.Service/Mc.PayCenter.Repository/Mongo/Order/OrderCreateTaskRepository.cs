using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Order;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Order
{
    /// <summary>
    /// 订单创建任务
    /// </summary>
    [DependencyIoc(typeof(IOrderCreateTaskRepository))]
    public class OrderCreateTaskRepository : PayCenterBaseRepository<OrderCreateTask, long>, IOrderCreateTaskRepository
    {
        public Task<OrderCreateTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(OrderCreateTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(OrderCreateTask.Locked), false),
                Filter.Lte(nameof(OrderCreateTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(OrderCreateTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(OrderCreateTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(OrderCreateTask.LockedTime), lockTime).Set(nameof(OrderCreateTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
