using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(AccountRouteRuleRepoisotry))]
    public class AccountRouteRuleRepoisotry : BaseRepositoryAsync<AccountRouteRule, long>
    {
        public async Task<Tuple<List<AccountRouteRule>, long>> GetPage(int pageIndex, int pageSize)
        {
            var list = await GetListAsync(null, null, a => a.ID, SortType.Ascending, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(Filter.Empty);
            return new Tuple<List<AccountRouteRule>, long>(list, count);
        }

        public async Task<List<AccountRouteRule>> GetAll(int appid)
        {
            var filter = Filter.Empty;
            if (appid > 0)
                filter = Filter.Eq(nameof(AccountRouteRule.AppId), appid);
            var projection = Projection.Include(nameof(AccountRouteRule.ID))
                                       .Include(nameof(AccountRouteRule.RuleName))
                                       .Include(nameof(AccountRouteRule.AppId));
            var sort = Sort.Ascending(nameof(AccountRouteRule.ID));
            return await GetListAsync(filter, projection, sort);
        }
        /// <summary>
        /// 根据appId获取
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<AccountRouteRule> GetByAppId(int appid)
        {
            var filter = Filter.Eq(nameof(AccountRouteRule.AppId), appid);
            var sort = Sort.Ascending(nameof(AccountRouteRule.ID));
            return await GetAsync(filter,null,sort);
        }
    }
}
