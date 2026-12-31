using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.PayAccountConfig
{

    [DependencyIoc(typeof(RouteConfigService))]
    public class RouteConfigService
    {
        static AccountRouteRuleRepoisotry _ruleRepoisotry = GlobalAppContext.ServiceProvider.GetRequiredService<AccountRouteRuleRepoisotry>();
        static RouteConfigService _instance;

        public static RouteConfigService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock(typeof(RouteConfigService))
                        _instance=new RouteConfigService();
                }
                return _instance;
            }
        }

        public async Task AddRoute(AccountRouteRule rule)
        {
            await _ruleRepoisotry.InsertAsync(rule);
        }

        public async Task Remove(long id)
        {
            await _ruleRepoisotry.DeleteOneAsync(id);
        }

        public async Task<Tuple<List<AccountRouteRule>, long>>  GetPage(int pageIndex, int pageSize)
        {
            return await _ruleRepoisotry.GetPage(pageIndex, pageSize);
        }

        public async Task<List<AccountRouteRule>> GetAll(int appid=0)
        {
            return await _ruleRepoisotry.GetAll(appid);
        }

        public async Task<AccountRouteRule> GetById(long id)
        {
            return await _ruleRepoisotry.GetAsync(id);
        }
        /// <summary>
        /// 根据appId获取账号路由规则
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<AccountRouteRule> GetByAppId(int appid)
        {
            return await _ruleRepoisotry.GetByAppId(appid);
        }
    }
}
