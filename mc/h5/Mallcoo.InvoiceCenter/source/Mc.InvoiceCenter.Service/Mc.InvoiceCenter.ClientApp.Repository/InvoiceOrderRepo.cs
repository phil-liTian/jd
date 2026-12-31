using Mc.InvoiceCenter.BaseRepository.Mongo;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Repository
{
    /// <summary>
    /// 发票订单
    /// </summary>
    public class InvoiceOrderRepo : InvoiceCenterBaseRepository_Mongo<InvoiceOrder, long>
    {
        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task ChangeOrderStatus(long mallID, long oid, InvoiceStatus status)
        {
            var model = await GetAsync(oid);
            model.InvoiceStatus = status;
            await UpdateOneAsync(Filter.Where(o => o.ID == oid && o.MallID == mallID), model, false);
        }

        public async Task AddRetryCount(InvoiceOrder order)
        {
            try
            {
                order.RetryCount += 1;
                await UpdateOneAsync(s => s.ID == order.ID, x => x.Set(f => f.RetryCount, order.RetryCount));
            }
            catch { }
        }
    }
}
