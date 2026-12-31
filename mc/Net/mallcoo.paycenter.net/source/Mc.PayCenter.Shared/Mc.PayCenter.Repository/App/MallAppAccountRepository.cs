using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(MallAppAccountRepositoryAsync))]
    public class MallAppAccountRepositoryAsync : BaseRepositoryAsync<MallAppAccount, string>
    {
        private FilterDefinition<MallAppAccount> filter;

        public async System.Threading.Tasks.Task Add(MallAppAccount entity)
        {
            await this.InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
        }

        public async Task<Tuple<List<MallAppAccount>, long>> GetList(long mallID, int appId, bool? enabled, bool? customPayAccount, int skip = 0, int limit = 10)
        {
            long count = await GetSelectWhere(mallID, appId, enabled, customPayAccount);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(MallAppAccount.ID)), limit: limit, skip: skip);
            return new Tuple<List<MallAppAccount>, long>(list, count);
        }

        public async Task<MallAppAccount> Edit(MallAppAccount entity)
        {
            UpdateDefinition<MallAppAccount> update = Update
                   .Set(nameof(MallAppAccount.Enabled), entity.Enabled)
                   .Set(nameof(MallAppAccount.CustomPayAccount), entity.CustomPayAccount)
                   .Set(nameof(MallAppAccount.PayAccount), entity.PayAccount)
                   .Set(nameof(MallAppAccount.UpdateUserId), entity.UpdateUserId)
                   .Set(nameof(MallAppAccount.UpdateUserName), entity.UpdateUserName)
                   .Set(nameof(MallAppAccount.MallAccount),entity.MallAccount)
                   .Inc(nameof(MallAppAccount.Version), 1)
                   .Set(nameof(MallAppAccount.UpdateTime), entity.UpdateTime);

            filter = Filter.And(Filter.Eq(nameof(MallAppAccount.ID), entity.ID));
           return await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        public async Task<bool> IsMallAppExists(string id)
        {
            var filter = Filter.Eq(nameof(MallAccount.ID), id);

            return await base.GetAsync(filter) != null;
        }

        private async Task<long> GetSelectWhere(long mallID, int appId, bool? enabled, bool? customPayAccount)
        {
            filter = Filter.Empty;

            if (mallID > 0)
            {
                filter =filter &  Filter.And(filter, Filter.Eq(nameof(MallAppAccount.MallId), mallID));
            }
            if (appId > 0)
            {
                filter = filter & Filter.And(filter, Filter.Eq(nameof(MallAppAccount.AppId), appId));
            }
            if (enabled.HasValue)
            {
                filter = filter & Filter.And(filter, Filter.Eq(nameof(MallAppAccount.Enabled), enabled));
            }
            if (customPayAccount.HasValue)
            {
                filter = filter & Filter.And(filter, Filter.Eq(nameof(MallAppAccount.CustomPayAccount), customPayAccount));
            }

            return await base.CountAsync(filter: filter);
        }
    }
}