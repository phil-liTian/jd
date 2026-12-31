using System;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPaySortRepository:IMongoRepository<PaySort,String>
    {
        Task<PaySort> GetByMallId(long mallId);
    }
}
