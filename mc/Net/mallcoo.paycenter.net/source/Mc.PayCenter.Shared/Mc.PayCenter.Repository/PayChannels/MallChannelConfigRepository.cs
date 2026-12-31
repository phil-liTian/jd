using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayChannels
{
    [DependencyIoc(typeof(MallChannelConfigRepository))]
    public class MallChannelConfigRepository:BaseRepositoryAsync<MallChannelConfig,string>
    {
        public async Task<Tuple<List<MallChannelConfig>, long>> GetPage(long mallid, int pageSize, int pageIndex)
        {
            var filter = Filter.Empty;
            if (mallid > 0)
                filter = Filter.Eq(nameof(MallChannelConfig.MallId), mallid);
            var list = await GetListAsync(filter, null, null, pageSize, (pageIndex - 1)*pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MallChannelConfig>, long>(list, count);
        }
    }
}
