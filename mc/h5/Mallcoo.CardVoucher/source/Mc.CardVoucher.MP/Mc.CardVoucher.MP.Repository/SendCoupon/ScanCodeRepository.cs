using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 扫码信息表-异步仓储
    /// </summary>
    public class ScanCodeRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<ScanCode, string>
    {
        #region 新增扫码信息

        /// <summary>
        /// 新增扫码信息
        /// </summary>
        /// <param name="sc">扫码信息</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task Add(ScanCode sc)
        {
            return this.InsertAsync(sc);
        } 

        #endregion
    }
}
