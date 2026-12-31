using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum.PayChannels;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayChannels
{
    [DependencyIoc(typeof(PayChannelGroupRepository))]
    public class PayChannelGroupRepository : BaseRepositoryAsync<PayChannelGroup, int>
    {
        public Task<PayChannelGroup> GetById(int id)
        {
            return base.GetAsync(id);
        }

        public System.Threading.Tasks.Task UpdateGroup(PayChannelGroup group)
        {
            if (group.ID == 0)
                return base.InsertAsync(group);
            return base.UpdateOneAsync(a => a.ID == group.ID, group);
        }

        public Task<List<PayChannelGroup>> GetGroupsByMallId(long mallId = 0, int appid = 0)
        {
            var filter = Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Public);
            if (mallId != 0)
                filter = Filter.Or(filter,Filter.And(
                    Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Mall),
                    Filter.In(nameof(PayChannelGroup.MallIds), new List<long> {mallId})
                    ));
            else
                filter = Filter.Or(filter, Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.Mall));
            if (appid != 0)
                filter = Filter.Or(filter,
                    Filter.And(Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.App),
                        Filter.In(nameof(PayChannelGroup.AppIds), new List<long> {appid})));
            else
                filter = Filter.Or(filter, Filter.Eq(nameof(PayChannelGroup.ChannelType), PayChannelType.App));
            //var project = Projection.Include(nameof(PayChannelGroup.ID)).Include(nameof(PayChannelGroup.GroupName));
            return GetListAsync(filter);
        }

        /// <summary>
        /// 修改支付渠道组应用范围类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateAppRangeType(PayChannelGroup entity)
        {
            UpdateDefinition<PayChannelGroup> update = Update
                .Set(nameof(PayChannelGroup.AppRangeType), entity.AppRangeType);
            //.Set(nameof(AppAccount.NotifyExceptionPay),entity.NotifyExceptionPay);
            var filter = Filter.And(Filter.Eq(nameof(PayChannelGroup.ID), entity.ID));
            await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }
    }
}
