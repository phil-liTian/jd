using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{

    [DependencyIoc(typeof(IOfflineChannelSignFlowRepository))]
    public class OfflineChannelSignFlowRepository : PayCenterBaseRepository<OfflineChannelSignFlow, long>, IOfflineChannelSignFlowRepository
    {

    }
}
