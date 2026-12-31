using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ICmbNoSecPayHistoryRepository))]
    public class CmbNoSecPayHistoryRepository : PayCenterBaseRepository<CmbNoSecPayHistory, long>, ICmbNoSecPayHistoryRepository
    {
        public async Task<CmbNoSecPayHistory> GetByMallIdOrderId(long mallId, string orderId)
        {
            var filter = Filter.Eq(nameof(CmbNoSecPayHistory.MallId), mallId);
            filter = Filter.And(filter, Filter.Eq(nameof(CmbNoSecPayHistory.PayOrderId), orderId));
            return await base.GetAsync(filter);
        }

    }

}
