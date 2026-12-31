using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Logs;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOrderLogRepository:IMongoRepository<OrderLog,long>
    {
        Task<List<OrderLog>> GetByNo(string orderNo);
        Task<List<OrderLog>> GetByRefundNo(string refundNo);
        Task<List<string>> GetAllOrderNo();
    }
}
