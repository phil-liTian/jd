using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IRouteRuleRepository))]
    public class RouteRuleRepository:PayCenterBaseRepository<AccountRouteRule,long>,IRouteRuleRepository
    {
    }
}
