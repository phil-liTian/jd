using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Repository
{
    /// <summary>
    /// 券生命周期表 - es仓储
    /// </summary>
    //public class CouponLifeCycle_ESRepository : CardVoucherBaseRepositoryAsync_ES<CouponLifeCycle, string>
    //{
    //    /// <summary>
    //    /// 根据券ID集合获取对应的生命周期集合
    //    /// </summary>
    //    /// <param name="couponIds"></param>
    //    /// <returns></returns>
    //    public async Task<List<CouponLifeCycle>> GetListByCouponIds(List<long> couponIds)
    //    {
    //        QueryContainer allQuery = new QueryContainer(new TermsQuery() { Field = "CVIID", Terms = couponIds.ConvertAll(x => (object)x) });

    //        var data = await base.GetListAsync(filterFunc: x => allQuery, limit: 9999);
    //        return data.Item2;
    //    }
    //}
}
