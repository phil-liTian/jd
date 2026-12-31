using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICmbNoSecPayHistoryRepository : IMongoRepository<CmbNoSecPayHistory, long>
    {
        /// <summary>
        /// 根据商场Id和支付单号获取招行无感停车支付记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<CmbNoSecPayHistory> GetByMallIdOrderId(long mallId, string orderId);
    }

}
