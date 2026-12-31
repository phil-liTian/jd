using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IManualResultRepository:IMongoRepository<ManualResult,long>
    {
        Task<List<ManualResult>> GetResultsByTaskId(int pageSize,long lastId,long taskId);
    }
}
