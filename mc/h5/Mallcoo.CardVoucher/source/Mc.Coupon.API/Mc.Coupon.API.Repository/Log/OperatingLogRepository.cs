using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 日志记录-异步仓储
    /// </summary>
    public class OperatingLogRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<OperatingLog, string>
    {
        #region 新增操作日志

        /// <summary>
        /// 新增操作日志
        /// </summary>
        /// <param name="operatingLog">操作日志实体</param>
        /// <returns></returns>
        internal async Task Add(OperatingLog operatingLog)
        {
            await this.InsertAsync(operatingLog);
        } 

        #endregion
    }
}
