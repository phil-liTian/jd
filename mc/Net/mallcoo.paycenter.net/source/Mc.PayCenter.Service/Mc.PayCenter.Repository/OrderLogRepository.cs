using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IOrderLogRepository))]
    public class OrderLogRepository:PayCenterBaseRepository<OrderLog,long>,IOrderLogRepository
    {
        public async  Task<List<OrderLog>> GetByNo(string orderNo)
        {
            var filter = Filter.Eq(nameof(OrderLog.OrderNo), orderNo);
            return await GetListAsync(filter);
        }

        public async Task<List<OrderLog>> GetByRefundNo(string refundNo)
        {
            var filter = Filter.Eq(nameof(OrderLog.RefundNo), refundNo);
            return await GetListAsync(filter);
        }

        public async Task<List<string>> GetAllOrderNo()
        {
            var filter = Filter.Empty;
            var fields = Projection.Include(nameof(OrderLog.OrderNo));
            var oids = await GetListAsync(filter, fields);
            return oids.Select(a => a.OrderNo).ToList();
        }
    }
}
