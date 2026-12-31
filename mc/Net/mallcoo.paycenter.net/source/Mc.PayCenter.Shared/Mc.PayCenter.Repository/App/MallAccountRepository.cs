using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.App
{

    [DependencyIoc(typeof(MallAccountRepositoryAsync))]
    public class MallAccountRepositoryAsync : BaseRepositoryAsync<MallAccount, long>
    {
        private FilterDefinition<MallAccount> filter;

        public async System.Threading.Tasks.Task Add(MallAccount entity)
        {
            await this.InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
        }

        public async System.Threading.Tasks.Task Edit(MallAccount entity)
        {
            UpdateDefinition<MallAccount> update = Update
                   .Set(nameof(MallAccount.PayAccount), entity.PayAccount)
                   .Set(nameof(MallAccount.UpdateUserId), entity.UpdateUserId)
                   .Set(nameof(MallAccount.UpdateUserName), entity.UpdateUserName)
                   .Set(nameof(MallAccount.UpdateTime), entity.UpdateTime);
            filter = Filter.And(Filter.Eq(nameof(MallAccount.ID), entity.ID));
            await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        public async Task<bool> IsMallExists(long id)
        {
            var filter = Filter.Eq(nameof(MallAccount.ID), id);

            return await base.GetAsync(filter) != null;
        }

        public async Task<Tuple<List<MallAccount>, long>> GetList(long id, int skip = 0, int limit = 10)
        {
            long count = await GetSelectWhere(id);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(MallAccount.ID)), limit: limit, skip: skip);
            return new Tuple<List<MallAccount>, long>(list, count);
        }

        private async Task<long> GetSelectWhere(long id)
        {
            filter = Filter.Empty;

            if (id > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MallAccount.ID), id));
            }

            return await base.CountAsync(filter: filter);
        }
    }
}