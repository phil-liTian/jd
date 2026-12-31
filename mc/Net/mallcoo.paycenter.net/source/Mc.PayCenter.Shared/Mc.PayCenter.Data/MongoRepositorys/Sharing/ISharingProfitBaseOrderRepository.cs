using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账基础订单仓储
    /// </summary>
    public interface ISharingProfitBaseOrderRepository : IMongoRepository<SharingProfitBaseOrder, long>
    {

        /// <summary>
        /// 获取分账基础订单列表
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<List<SharingProfitBaseOrder>> GetOrdersByPayOrderId(string payOrderId);
    }
}
