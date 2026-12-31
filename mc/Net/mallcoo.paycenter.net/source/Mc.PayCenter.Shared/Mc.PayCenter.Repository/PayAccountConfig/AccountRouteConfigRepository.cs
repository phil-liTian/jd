using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(AccountRouteConfigRepository))]
    public class AccountRouteConfigRepository : BaseRepositoryAsync<AccountRouteConfig, String>
    {
        public async Task<Tuple<List<Entity.PayAccountConfig.AccountRouteConfig>, long>> GetPage(IEnumerable<long> mallList, AccountType accountType,
         long mallId, long projectId, long ruleid, int appid, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;
            if (mallList != null)
                filter = Filter.And(filter,
                    Filter.In(nameof(Entity.PayAccountConfig.AccountRouteConfig.MallId), mallList));
            if (accountType != AccountType.None)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.AccountRouteConfig.AccountType), accountType));
            if (mallId != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.AccountRouteConfig.MallId), mallId));
            if (projectId != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.AccountRouteConfig.ProjectId), projectId));
            if (appid != 0)
                filter = Filter.And(filter,
                    Filter.Eq(nameof(Entity.PayAccountConfig.AccountRouteConfig.AppId), appid));
            var sort = Sort.Ascending(nameof(Entity.PayAccountConfig.AccountRouteConfig.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<Entity.PayAccountConfig.AccountRouteConfig>, long>(list, count);
        }

        /// <summary>
        /// 获取所有的账号路由
        /// </summary>
        /// <returns></returns>
        public Task<List<AccountRouteConfig>> GetAccountRoutes()
        {
            return this.GetListAsync();
        }
    }
}
