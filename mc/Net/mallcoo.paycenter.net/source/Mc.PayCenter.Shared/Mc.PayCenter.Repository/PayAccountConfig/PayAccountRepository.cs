using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(PayAccountRepository))]
    public class PayAccountRepository : BaseRepositoryAsync<Entity.PayAccountConfig.PayAccountConfig, String>
    {
        public async Task<Tuple<List<Entity.PayAccountConfig.PayAccountConfig>, long>> GetPage(IEnumerable<long> mallList, AccountType accountType,
            long mallId, long projectId, long ruleid, int appid, int pageIndex, int pageSize)
        {

            var filter = Filter.Empty;
            if (mallList != null)
                filter = Filter.And(filter,
                    Filter.In(nameof(Entity.PayAccountConfig.PayAccountConfig.MallId), mallList));
            if (accountType != AccountType.None)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.AccountType), accountType));
            if (mallId != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.MallId), mallId));
            if (projectId != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.ProjectId), projectId));
            if (appid != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.AppId), appid));
            var sort = Sort.Ascending(nameof(Entity.PayAccountConfig.PayAccountConfig.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<Entity.PayAccountConfig.PayAccountConfig>, long>(list, count);
        }

        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetByType(AccountType type, long mallId, int appId)
        {
            var filter = Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.AccountType), type);
            switch (type)
            {
                case AccountType.Mall:
                    filter = Filter.And(filter,
                        Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.MallId), mallId));
                    break;
                case AccountType.MallApp:
                    filter = Filter.And(filter,
                        Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.MallId), mallId));
                    filter = Filter.And(filter,
                        Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.AppId), appId));
                    break;
            }
            var projection = Projection.Include(nameof(Entity.PayAccountConfig.PayAccountConfig.ID))
                .Include(nameof(Entity.PayAccountConfig.PayAccountConfig.DisplayName))
                .Include(nameof(Entity.PayAccountConfig.PayAccountConfig.AccountType));
            return await GetListAsync(filter, projection);
        }


        /// <summary>
        /// 根据mallId获取支付账号--刷数据使用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetAccountListByMallId(long mallId)
        {
            var filter = Filter.Eq(nameof(Entity.PayAccountConfig.PayAccountConfig.MallId), mallId);
            return await GetListAsync(filter);
        }
    }
}
