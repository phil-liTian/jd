using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{

    [DependencyIoc(typeof(ServiceAccountRepository))]
    public class ServiceAccountRepository: BaseRepositoryAsync<ServiceAccount,long>
    {
        public async Task<Tuple<List<ServiceAccount>, long>> GetPage(int pageIndex, int pageSize)
        {
            var list = await GetListAsync(null, null, a => a.ID, SortType.Ascending, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(Filter.Empty);
            return new Tuple<List<ServiceAccount>, long>(list, count);
        }

        public async Task<List<ServiceAccount>> GetAll()
        {
            var filter = Filter.Empty;
            var sort = Sort.Ascending(nameof(ServiceAccount.ID));
            var projection = Projection.Include(nameof(ServiceAccount.ID)).Include(nameof(ServiceAccount.ParentAppId));
            return await GetListAsync(filter, projection, sort);
        }
    }
}
