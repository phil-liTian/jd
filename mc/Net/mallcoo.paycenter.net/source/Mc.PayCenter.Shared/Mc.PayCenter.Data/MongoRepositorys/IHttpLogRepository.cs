using Mc.PayCenter.Entity.Logs;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IHttpLogRepository : IMongoRepository<HttpLog, long>
    {
    }
}
