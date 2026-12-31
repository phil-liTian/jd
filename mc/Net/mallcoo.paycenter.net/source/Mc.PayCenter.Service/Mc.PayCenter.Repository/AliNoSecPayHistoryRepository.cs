using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAliNoSecPayHistoryRepository))]
    public class AliNoSecPayHistoryRepository : PayCenterBaseRepository<AliNoSecPayHistory, string>, IAliNoSecPayHistoryRepository
    {
        public async Task<AliNoSecPayHistory> GetByMallIdOrderId(long mallId, string orderId)
        {
            var filter = Filter.Eq(nameof(AliNoSecPayHistory.MallId), mallId);
            filter = Filter.And(filter, Filter.Eq(nameof(AliNoSecPayHistory.OrderId), orderId));
            return await base.GetAsync(filter);
        }
    }
}
