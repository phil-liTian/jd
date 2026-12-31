using Mc.PayCenter.Entity.FundOversea;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{

    /// <summary>
    /// 创建资金出境单任务仓储
    /// </summary>
    public interface ICreateFundOverseaOrderTaskRepository : IMongoRepository<FundOverseaOrderCreateTask, string>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundOverseaOrderCreateTask> GetOneTask(int timeOfLock);
    }
}
