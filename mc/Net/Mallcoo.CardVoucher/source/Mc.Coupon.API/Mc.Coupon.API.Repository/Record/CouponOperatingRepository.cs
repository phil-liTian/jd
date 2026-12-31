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
    /// 券生命周期表-异步仓储
    /// </summary>
    public class CouponLifeCycleRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponLifeCycle, string>
    {
        ///// <summary>
        ///// 获取指定券的全部生命周期数据
        ///// </summary>
        ///// <param name="mid">MallID</param>
        ///// <param name="cviID">券ID</param>
        ///// <returns></returns>
        //public async Task<List<CouponLifeCycle>> GetListByCVIID(long mid, long cviID)
        //{
        //    return await GetListAsync(x => x.CardVoucherInfoID == cviID && x.MallID == mid);
        //}

        public async Task Add(CouponLifeCycle entity)
        {
            await InsertAsync(entity);
        }
    }
}
