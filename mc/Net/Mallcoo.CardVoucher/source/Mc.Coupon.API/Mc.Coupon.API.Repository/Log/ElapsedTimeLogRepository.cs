using Mc.CardVoucher.Entity.Log;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 耗时日志记录 - 异步仓储
    /// </summary>
    public class ElapsedTimeLogRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<ElapsedTimeLog, string>
    {
        #region 批量新增日志
        /// <summary>
        /// 批量新增日志
        /// </summary>
        /// <param name="etList">实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<ElapsedTimeLog> etlList)
        {
            await InsertBatchAsync(etlList);
        }
        #endregion
    }
}
