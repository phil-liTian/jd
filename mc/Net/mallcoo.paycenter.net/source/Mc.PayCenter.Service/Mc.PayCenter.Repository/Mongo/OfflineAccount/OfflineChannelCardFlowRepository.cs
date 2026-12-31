using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{

    [DependencyIoc(typeof(IOfflineChannelCardFlowRepository))]
    public class OfflineChannelCardFlowRepository : PayCenterBaseRepository<OfflineChannelCardFlow, long>, IOfflineChannelCardFlowRepository
    {

    }
}