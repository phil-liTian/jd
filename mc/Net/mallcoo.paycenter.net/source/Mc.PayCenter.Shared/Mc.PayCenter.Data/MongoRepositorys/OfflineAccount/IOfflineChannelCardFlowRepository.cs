using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 线下渠道开卡流水仓储
    /// </summary>
    public interface IOfflineChannelCardFlowRepository : IMongoRepository<OfflineChannelCardFlow, long>
    {

    }
}