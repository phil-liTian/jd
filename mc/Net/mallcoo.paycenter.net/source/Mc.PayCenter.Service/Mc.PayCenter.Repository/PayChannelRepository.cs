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
    [DependencyIoc(typeof(IPayChannelRepository))]
    public class PayChannelRepository : PayCenterBaseRepository<PayChannelInfo, long>, IPayChannelRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="gids"></param>
        /// <param name="plat"></param>
        /// <returns></returns>
        public Task<List<PayChannelInfo>> GetByGids(IEnumerable<int> gids, int plat)
        {
            var filter = Filter.And(Filter.In(nameof(PayChannelInfo.GroupId), gids),
                Filter.In(nameof(PayChannelInfo.AllowPlatforms), new[] { plat }));
            return GetListAsync(filter);
        }

        /// <summary>
        /// 通过支付平台获取支付应用
        /// </summary>
        /// <param name="gids"></param>
        /// <param name="plat"></param>
        /// <returns></returns>
        public Task<List<PayChannelInfo>> GetByPlatform(int plat)
        {
            var filter = Filter.In(nameof(PayChannelInfo.AllowPlatforms), new[] { plat });
            return GetListAsync(filter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Task<PayChannelInfo> GetByEnum(int value)
        {
            var filter = Filter.Eq(nameof(PayChannelInfo.EnumValue), value);
            return GetAsync(filter);
        }


        public Task<List<PayChannelInfo>> GetByGroupIds(IEnumerable<int> gids)
        {
            var filter = Filter.In(nameof(PayChannelInfo.GroupId), gids);
            return GetListAsync(filter);
        }
    }
}
