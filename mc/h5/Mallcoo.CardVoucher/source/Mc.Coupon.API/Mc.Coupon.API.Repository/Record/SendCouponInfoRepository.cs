using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.Record
{
    /// <summary>
    /// 发券信息表-异步仓储
    /// </summary>
    public class SendCouponInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponInfo, string>
    {
        #region 通过ID查询发券信息
        /// <summary>
        /// 通过ID查询发券信息
        /// </summary>
        /// <param name="id">发券ID</param>
        /// <returns></returns>
        public Task<SendCouponInfo> GetByID(string id)
        {
            return this.GetAsync(id);
        }
        #endregion
    }
}
