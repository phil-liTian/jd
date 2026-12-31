using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(PaySortRepository))]
    public class PaySortRepository : BaseRepositoryAsync<PaySort, String>
    {
        public async Task<PaySort> GetByMallId(long mallId)
        {
            var filter = Filter.Eq(nameof(Entity.Pay.PaySort.MallId), mallId);
            return await GetAsync(filter);
        }

      
        public async Task<PaySort> Edit(PaySort entity)
        {
            if (string.IsNullOrEmpty(entity.ID))
            {
                await InsertAsync(entity);
                return entity;
            }
            var filter = Filter.Eq(nameof(Entity.Pay.PaySort.ID), entity.ID);
            return await FindOneAndUpdateAsync(filter, entity);
        }
    }

}
