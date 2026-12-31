using Mc.PayCenter.Entity.CustomDeclare;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 报关查询任务仓储
    /// </summary>
    public interface ICustomDeclareQueryTaskRepository : IMongoRepository<CustomDeclareQueryTask, string>
    {
        Task<CustomDeclareQueryTask> GetOneTask(int timeOfLock);
    }
}
