using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOrderQueryTaskRepository:IMongoRepository<OrderQueryTask,string>
    {
        /// <summary>
        /// 通过订单号删除订单查询任务
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task RemoveTaskByOrderNo(string orderNo);
        /// <summary>
        /// 获取待处理任务
        /// </summary>
        /// <param name="pageSize">条数</param>
        /// <param name="lastId">上次取出最后一条ID</param>
        /// <returns></returns>
        Task<List<OrderQueryTask>> GetWaittingTask(int pageSize, string lastId);

        Task<OrderQueryTask> GetOneTask(int timeOfLock);
    }
}
