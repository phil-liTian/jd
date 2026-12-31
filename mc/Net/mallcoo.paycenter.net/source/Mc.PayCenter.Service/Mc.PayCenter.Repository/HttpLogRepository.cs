using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IHttpLogRepository))]
    public class HttpLogRepository : PayCenterBaseRepository<HttpLog, long>, IHttpLogRepository
    {
    }
}
