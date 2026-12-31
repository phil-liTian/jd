using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 开票结果查询任务仓储
    /// </summary>
    public interface IInvoiceOrderRepository : IMongoRepository<InvoiceOrder, String>
    {
        /// <summary>
        /// 是否存在相同的订单号
        /// </summary>
        /// <param name="statusList"></param>
        /// <param name="payOrderList"></param>
        /// <returns></returns>
        Task<bool> IsExistSamePayOrderId(List<InvoiceOrderStatus> statusList, List<string> payOrderList);
    }
}
