using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 开票记录
    /// </summary>
    public class ActivityBillingRecordRepo : MallSPBaseRepository_Mongo<Mall.Entity.ActivityBillingRecord, long>
    {
        #region 修改状态
        /// <summary>
        /// 修改状态[由开票中改为对应状态]
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="invoiceOrderNo">发票中心订单号</param>
        /// <param name="status">状态【1、开票中；2、成功；3；失败】</param>
        /// <returns></returns>
        public async Task ModifyBillingState(long mallID,string invoiceOrderNo,int status)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.InvoiceOrderNo, invoiceOrderNo),
                                Filter.Eq(x => x.Status, 1)
                );
            var update = Update.Set(x => x.Status, status);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion
    }
}
