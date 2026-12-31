using Mc.PayCenter.Entity;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{

    /// <summary>
    /// 进件状态变更通知任务仓储
    /// </summary>
    public interface IApplyMentStateChangeNotifyTaskRepository : IMongoRepository<ApplyMentStateChangeNotifyTask, long>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<ApplyMentStateChangeNotifyTask> GetOneTask(int timeOfLock);
    }
}
