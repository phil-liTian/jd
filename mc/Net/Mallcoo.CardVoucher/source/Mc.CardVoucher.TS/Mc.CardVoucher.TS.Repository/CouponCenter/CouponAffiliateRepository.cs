using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.TS.Repository.CouponCenter
{
    ///// <summary>
    ///// 券中心 - 券附属模板表 异步仓储
    ///// </summary>
    //public class CouponAffiliateRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponAffiliate, string>
    //{
    //    /// <summary>
    //    /// 根据券ID集合批量获取其对应的附属信息 - 【券节点变更通知专用】
    //    /// </summary>
    //    /// <param name="couponIDs">券ID集合</param>
    //    /// <returns></returns>
    //    public async Task<List<CouponAffiliate>> GetListForUseStateNotify(IEnumerable<long> couponIDs)
    //    {
    //        var filter = Filter.Where(x => couponIDs.Contains(x.CouponID));
    //        var projection = Projection.Include(x => x.CouponID)
    //            .Include(x => x.CouponCenterRuleNo)
    //            .Include(x => x.SingleCosts)
    //            .Include(x => x.Subsidy)
    //            .Include(x => x.ShowType)
    //            .Include(x => x.Remark1)
    //            .Include(x => x.Remark2)
    //            .Include(x => x.Remark3)
    //            .Include(x => x.Remark4);
    //        return await GetListAsync(filter, projection);
    //    }

    //    /// <summary>
    //    /// 根据券ID集合获取其对应的附属信息 - 【券即将过期时间记录专用】
    //    /// </summary>
    //    /// <param name="couponIDs"></param>
    //    /// <returns></returns>
    //    public async Task<List<CouponAffiliate>> GetListForBeToExpireRecord(IEnumerable<long> couponIDs)
    //    {
    //        var filter = Filter.Where(x => couponIDs.Contains(x.CouponID));
    //        var projection = Projection.Include(x => x.CouponID).Include(x => x.ExpireMsgTime);

    //        return await GetListAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
    //    }
    //}
}
