using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{


    [DependencyIoc(typeof(IPayParamsHistoryRepository))]

    public class PayParamsHistoryRepository : PayCenterBaseRepository<PayParamsHistory, long>, IPayParamsHistoryRepository
    {
        public async Task<PayParamsHistory> GetByUserIdOrderIdChannel(long userId, string orderId, int channel)
        {
            var filter = Filter.Eq(nameof(PayParamsHistory.PayOrderId), orderId);
            filter = Filter.And(filter, Filter.Eq(nameof(PayParamsHistory.UserId), userId), Filter.Eq(nameof(PayParamsHistory.Channel), channel));
            return await base.GetAsync(filter);
        }
    }
}
