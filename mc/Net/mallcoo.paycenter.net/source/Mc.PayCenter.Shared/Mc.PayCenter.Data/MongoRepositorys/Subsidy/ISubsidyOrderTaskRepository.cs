using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 补差任务表，补差全部是异步的
    /// </summary>
    public interface ISubsidyOrderTaskRepository : IMongoRepository<SubsidyOrderTask, String>
    {
        /// <summary>
        /// 添加补差订单
        /// </summary>
        /// <param name="orderExtends"></param>
        /// <returns></returns>
        Task AddSubSidyOrders(List<PayOrderExtend> orderExtends);

        /// <summary>
        /// 添加补差订单业务
        /// </summary>
        /// <param name="orderExtends"></param>
        /// <returns></returns>
        Task AddSubSidyOrders(List<SubsidyOrderTask> orderExtends);

        /// <summary>
        /// 选取可以执行的任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubsidyOrderTask> GetOneTask(int timeOfLock);

    }
}
