using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayParamsHistoryRepository : IMongoRepository<PayParamsHistory, long>
    {
        Task<PayParamsHistory> GetByUserIdOrderIdChannel(long userId, string orderId, int channel);
    }
}
