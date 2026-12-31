using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository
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
        /// <param name="ol">操作日志实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(OperatingLog ol)
        {
            await this.InsertAsync(ol);
        }

        #endregion
    }
}
