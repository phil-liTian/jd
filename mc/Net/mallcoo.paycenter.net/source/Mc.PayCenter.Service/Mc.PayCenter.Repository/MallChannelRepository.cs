using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IMallChannelRepository))]
    public class MallChannelRepository:PayCenterBaseRepository<MallChannelConfig,string>,IMallChannelRepository
    {
        public Task<List<MallChannelConfig>> GetByChannels(IEnumerable<int> cids, long mallId)
        {
            var filter = Filter.And(Filter.Eq(nameof(MallChannelConfig.MallId), mallId),Filter.In(nameof(MallChannelConfig.Channel),cids));
            return GetListAsync(filter);
        }

        public Task<MallChannelConfig> GetByMid(long mallId, int value)
        {
            var filter = Filter.And(Filter.Eq(nameof(MallChannelConfig.MallId), mallId), 
                Filter.Eq(nameof(MallChannelConfig.Channel),value));
            return GetAsync(filter);
        }
    }
}
