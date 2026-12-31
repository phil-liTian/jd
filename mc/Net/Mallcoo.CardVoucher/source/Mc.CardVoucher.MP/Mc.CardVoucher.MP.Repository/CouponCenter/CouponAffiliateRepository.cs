using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 券中心 - 券附属模板表 异步仓储
    ///// </summary>
    //public class CouponAffiliateRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponAffiliate, string>
    //{
    //    /// <summary>
    //    /// 获取基础列的券附属模板信息列表
    //    /// </summary>
    //    /// <param name="couponIDList">券ID集合</param>
    //    /// <returns></returns>
    //    public async Task<List<CouponAffiliate>> GetPageList(List<long> couponIDList)
    //    {
    //        var filter = Filter.Where(x => couponIDList.Contains(x.CouponID));
    //        var projection = Projection.Include(x => x.ID).Include(x => x.CouponCenterRuleID).Include(x => x.CouponCenterRuleNo).Include(x => x.CouponID)
    //            .Include(x => x.SingleCosts).Include(x => x.Subsidy).Include(x => x.Subtitle)
    //            .Include(x => x.DiscountAmount).Include(x => x.InsteadMoney).Include(x => x.InsteadTime).Include(x => x.Deductible).Include(x => x.ReduceMoney)
    //            .Include(x => x.ExchangeInfo).Include(x => x.YouHuiInfo).Include(x => x.Desc)
    //            .Include(x => x.PartTimeList).Include(x => x.DPTList).Include(x => x.IsAllApplyBusiness).Include(x => x.ApplyChannelList).Include(x => x.UseDesc)
    //            .Include(x => x.GroupRuleNo).Include(x => x.ShopRuleNo).Include(x => x.DonationCount);
    //        return await GetListAsync(filter: filter, projection: projection);
    //    }

    //    ///// <summary>
    //    ///// 获取基础列的券附属模板信息列表【导出使用】
    //    ///// </summary>
    //    ///// <param name="couponIDList">券ID集合</param>
    //    ///// <returns></returns>
    //    //public async Task<List<CouponAffiliate>> GetExportList(List<long> couponIDList)
    //    //{
    //    //    var filter = Filter.Where(x => couponIDList.Contains(x.CouponID));
    //    //    var projection = Projection.Include(x => x.ID).Include(x => x.CouponCenterRuleID).Include(x => x.CouponCenterRuleNo)
    //    //        .Include(x => x.GroupRuleNo).Include(x => x.CouponID).Include(x => x.SingleCosts).Include(x => x.Subsidy).Include(x => x.Subtitle)
    //    //        .Include(x => x.DiscountAmount).Include(x => x.InsteadMoney).Include(x => x.InsteadTime).Include(x => x.Deductible)
    //    //        .Include(x => x.ReduceMoney).Include(x => x.ExchangeInfo).Include(x => x.YouHuiInfo).Include(x => x.Desc)
    //    //        .Include(x => x.PartTimeList).Include(x => x.DPTList).Include(x => x.IsAllApplyBusiness).Include(x => x.ApplyChannelList);
    //    //    return await GetListAsync(filter: filter, projection: projection);
    //    //}

    //    #region 获取券对应的模板编号列表
    //    /// <summary>
    //    /// 获取券对应的模板编号列表
    //    /// </summary>
    //    /// <param name="couponIDs">券ID集合</param>
    //    /// <returns></returns>
    //    public async Task<List<CouponAffiliate>> GetRuleNoList(IEnumerable<long> couponIDs)
    //    {
    //        var filter = Filter.Where(x => couponIDs.Contains(x.CouponID));
    //        var projection = Projection.Include(x => x.CouponID).Include(x => x.PlatformRuleNo)
    //            .Include(x => x.CouponCenterRuleNo).Include(x => x.GroupRuleNo);

    //        return await GetListAsync(filter: filter, projection: projection);
    //    }
    //    #endregion

    //    /// <summary>
    //    /// 根据券ID获取其对应的附属信息明细
    //    /// </summary>
    //    /// <param name="couponID">券ID</param>
    //    /// <returns></returns>
    //    public async Task<CouponAffiliate> GetDetailByCouponID(long couponID)
    //    {
    //        var filter = Filter.Where(x => x.CouponID == couponID);
    //        return await GetAsync(filter);
    //    }
    //}
}