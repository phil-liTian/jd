using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IMallSpecialChannelRepository))]
    public class MallSpecialChannelRepository: PayCenterBaseRepository<MallSpecialPayChannel,long>,IMallSpecialChannelRepository
    {
    }
}
