using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// /获取账号路由配置
    /// </summary>
    [DependencyIoc(typeof(IAccountRouteConfigService))]
    public class AccountRouteConfigService: IAccountRouteConfigService
    {
        readonly IAccountRouteConfigRepository _routeConfigRepository;

        public AccountRouteConfigService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _routeConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
        }

        /// <summary>
        /// 获取路由账号配置
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        public async Task<AccountRouteConfig> GetAccountRouteConfig(string configId)
        {
            var routeConfig = await _routeConfigRepository.GetAsync(configId);
            return routeConfig;
        }
    }
}
