using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Order
{
    /// <summary>
    /// 订单创建任务
    /// </summary>
    public interface IOrderCreateTaskRepository : IMongoRepository<OrderCreateTask, long>
    {
        Task<OrderCreateTask> GetOneTask(int timeOfLock);
    }
}
