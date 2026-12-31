using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayChannels
{
    [DependencyIoc(typeof(ChannelInfoRepository))]
    public class ChannelInfoRepository: BaseRepositoryAsync<PayChannelInfo,long>
    {
        public System.Threading.Tasks.Task UpdateChannelInfo(PayChannelInfo info)
        {
            if (info.ID==0)
                return base.InsertAsync(info);
            return base.UpdateOneAsync(a => a.ID == info.ID, info);
        }

        public Task<List<PayChannelInfo>> GetRenameableChannelsByGroupIds(IEnumerable<int> gids)
        {
            var filter = Filter.In(nameof(PayChannelInfo.GroupId), gids);
            filter = Filter.And(filter,
                Filter.Or(Filter.Eq(nameof(PayChannelInfo.ReIconabled), true),
                    Filter.Eq(nameof(PayChannelInfo.ReNameabled), true)));
            return GetListAsync(filter);
        }

        public Task<PayChannelInfo> GetByEnum(int enumValue)
        {
            var filter = Filter.Eq(nameof(PayChannelInfo.EnumValue), enumValue);
            return GetAsync(filter);
        }

        public Task<List<PayChannelInfo>> GetByGids(IEnumerable<int> gids)
        {
            var filter = Filter.In(nameof(PayChannelInfo.GroupId), gids);
            return GetListAsync(filter);
        }
    }
}
