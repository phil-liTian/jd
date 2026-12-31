using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayChannels;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IMallChannelRepository:IMongoRepository<MallChannelConfig,string>
    {
        Task<List<MallChannelConfig>> GetByChannels(IEnumerable<int> cids, long mallId);
        Task<MallChannelConfig> GetByMid(long mallId, int value);
    }
}
