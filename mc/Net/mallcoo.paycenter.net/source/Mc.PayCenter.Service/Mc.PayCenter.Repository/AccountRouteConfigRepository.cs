using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAccountRouteConfigRepository))]
    public class AccountRouteConfigRepository:PayCenterBaseRepository<AccountRouteConfig,String>,IAccountRouteConfigRepository
    {
        public async Task InsertMany(IEnumerable<AccountRouteConfig> configs)
        {
            foreach (var config in configs)
            {
                await InsertAsync(config);
            }
        }
        /// <summary>
        /// 根据MallId和appId获取支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<List<AccountRouteConfig>> GetEnabledConfigByMallIdAppId(long mallId, int appid)
        {
            var filter = Filter.Where(l => l.MallId ==mallId && l.AppId == appid && l.Enabled==true);
            var sort = Sort.Ascending(nameof(Entity.PayAccountConfig.AccountRouteConfig.AccountType));
            return await GetListAsync(filter);
        }
    }
}
