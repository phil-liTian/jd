using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAliNoSecPayHistoryRepository : IMongoRepository<AliNoSecPayHistory, string>
    {
        Task<AliNoSecPayHistory> GetByMallIdOrderId(long mallId, string orderId);
    }
}
