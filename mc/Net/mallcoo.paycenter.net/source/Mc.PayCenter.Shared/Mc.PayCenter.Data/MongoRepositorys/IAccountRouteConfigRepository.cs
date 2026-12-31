using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAccountRouteConfigRepository:IMongoRepository<AccountRouteConfig,String>
    {
        Task InsertMany(IEnumerable<AccountRouteConfig> configs);

        /// <summary>
        /// 根据MallId和appId获取支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        Task<List<AccountRouteConfig>> GetEnabledConfigByMallIdAppId(long mallId, int appid);
    }
}
