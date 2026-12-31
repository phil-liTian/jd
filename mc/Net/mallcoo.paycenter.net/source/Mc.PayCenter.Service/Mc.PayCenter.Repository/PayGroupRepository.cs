using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPayGroupRepository))]
    public class PayGroupRepository:PayCenterBaseRepository<PayChannelGroup,int>,IPayGroupRepository
    {
        public Task<List<PayChannelGroup>> GetByMallId(long mallId, int appid)
        {
            var filter = Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Public);
            if (mallId != 0)
                filter = Filter.Or(filter, Filter.And(
                    Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Mall),
                    Filter.In(nameof(PayChannelGroup.MallIds), new List<long> { mallId })
                    ));
            else
                filter = Filter.Or(filter, Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Mall));
            if (appid != 0)
                filter = Filter.Or(filter,
                    Filter.And(Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.App),
                        Filter.In(nameof(PayChannelGroup.AppIds), new List<long> { appid })));
            else
                filter = Filter.Or(filter, Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.App));
            //var project = Projection.Include(nameof(PayChannelGroup.ID)).Include(nameof(PayChannelGroup.GroupName));
            return GetListAsync(filter);
        }

        /// <summary>
        /// 根据gidss获取支付渠道组
        /// </summary>
        /// <param name="gids"></param>
        /// <returns></returns>
        public Task<List<PayChannelGroup>> GetByGids(List<int> gids)
        {
            var filter = Filter.In(nameof(PayChannelGroup.ID), gids);
            return GetListAsync(filter);
        }
    }
}
