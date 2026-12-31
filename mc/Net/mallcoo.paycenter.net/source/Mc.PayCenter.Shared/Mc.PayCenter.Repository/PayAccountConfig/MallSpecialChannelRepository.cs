using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(MallSpecialChannelRepository))]
    public class MallSpecialChannelRepository : BaseRepositoryAsync<MallSpecialPayChannel, long>
    {
        public async Task<Tuple<List<MallSpecialPayChannel>, long>> GetPage(List<long> mallList, long mallId, int pageIndex,
            int pageSize)
        {
            var filter = Filter.Empty;
            if (mallList?.Any() == true)
            {
                filter = Filter.And(filter, Filter.In(nameof(MallSpecialPayChannel.ID), mallList));
            }
            if (mallId > 0)
                filter = Filter.And(filter, Filter.Eq(nameof(MallSpecialPayChannel.ID), mallId));
            var sort = Sort.Ascending(nameof(MallSpecialPayChannel.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1)*pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MallSpecialPayChannel>, long>(list, count);
        }

        public System.Threading.Tasks.Task InserOrUpdate(MallSpecialPayChannel channel)
        {
            var filter = Filter.Eq(nameof(MallSpecialPayChannel.ID), channel.ID);
            return UpdateOneAsync(filter, channel, true);
        }

    }
}
