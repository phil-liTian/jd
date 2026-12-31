using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{

    /// <summary>
    /// 开票订单仓储
    /// </summary>
    [DependencyIoc(typeof(IInvoiceOrderRepository))]
    public class InvoiceOrderRepository : PayCenterBaseRepository<InvoiceOrder, string>, IInvoiceOrderRepository
    {
        /// <summary>
        /// 是否存在相同的订单号
        /// </summary>
        /// <param name="statusList"></param>
        /// <param name="payOrderList"></param>
        /// <returns></returns>
        public async Task<bool> IsExistSamePayOrderId(List<InvoiceOrderStatus> statusList, List<string> payOrderList)
        {
            var filter = Filter.Where(p => statusList.Contains(p.Status));
            filter = Filter.And(filter, Filter.AnyIn(nameof(InvoiceOrder.PayOrderIdList), payOrderList));
            var list = await base.GetListAsync(filter: filter,readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
