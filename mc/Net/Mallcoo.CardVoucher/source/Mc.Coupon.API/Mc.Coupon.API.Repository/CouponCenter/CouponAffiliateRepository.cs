using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券中心 - 券附属模板表 异步仓储
    /// </summary>
    //public class CouponAffiliateRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponAffiliate, string>
    //{
        //    #region 获取券对应的附属规则信息【核销接口专用】
        //    /// <summary>
        //    /// 获取券对应的附属规则信息【核销接口专用】
        //    /// </summary>
        //    /// <param name="couponIDs"></param>
        //    /// <returns></returns>
        //    public async Task<List<CouponAffiliate>> GetListForUse(IEnumerable<long> couponIDs)
        //    {
        //        //设置查询条件
        //        var affiliateFilter = Filter.Where(x => couponIDs.Contains(x.CouponID));
        //        //设置查询返回字段
        //        var affiliateProjection = Projection.Include(x => x.ID)
        //            .Include(x => x.CouponID)
        //            .Include(x => x.CouponCenterRuleNo)
        //            .Include(x => x.Name)
        //            .Include(x => x.IsThirdVCode)
        //            .Include(x => x.Type)
        //            .Include(x => x.Verification)
        //            .Include(x => x.IsPwdForVerify)
        //            .Include(x => x.PartTimeList)
        //            .Include(x => x.DPTList)
        //            .Include(x => x.IsAllApplyBusiness)
        //            .Include(x => x.ApplyChannelList)
        //            .Include(x => x.Deductible);

        //        return await GetListAsync(affiliateFilter, affiliateProjection);
        //    }
        //    #endregion

        //    #region 根据券ID获取券对应的转附属信息
        //    /// <summary>
        //    /// 根据券ID获取券对应的转附属信息
        //    /// </summary>
        //    /// <param name="couponID">券ID</param>
        //    /// <returns></returns>
        //    public async Task<CouponAffiliate> GetByCouponID(long couponID)
        //    {
        //        var filter = Filter.Where(x => x.CouponID == couponID);
        //        var projection = Projection.Exclude(x => x.CreateTime).Exclude(x => x.UpdateTime).Exclude(x => x.UpdateName).Exclude(x => x.UpdateID)
        //            .Exclude(x => x.Desc).Exclude(x => x.UseDesc);

        //        return await GetAsync(filter, projection);
        //    }
        //    #endregion

        //    #region 获取券对应的附属规则信息【CheckVCode接口专用】
        //    /// <summary>
        //    /// 获取券对应的附属规则信息【CheckVCode接口专用】
        //    /// </summary>
        //    /// <param name="couponID">券ID</param>
        //    /// <returns></returns>
        //    public async Task<CouponAffiliate> GetTopForCheckVCode(long couponID)
        //    {
        //        var filter = Filter.Where(x => x.CouponID == couponID);
        //        var projection = GetProjectionForCheckVCode();
        //        return await GetAsync(filter, projection);

        //    }

        //    /// <summary>
        //    /// 批量获取券对应的附属规则信息【CheckVCode接口专用】
        //    /// </summary>
        //    /// <param name="couponIDs"></param>
        //    /// <returns></returns>
        //    public async Task<List<CouponAffiliate>> GetListForCheckVCode(IEnumerable<long> couponIDs)
        //    {
        //        var filter = Filter.Where(x => couponIDs.Contains(x.CouponID));
        //        var projection = GetProjectionForCheckVCode();
        //        return await GetListAsync(filter, projection);
        //    }

        //    /// <summary>
        //    /// 获取券对应的附属规则信息的查询字段【CheckVCode接口专用】
        //    /// </summary>
        //    /// <returns></returns>
        //    private ProjectionDefinition<CouponAffiliate> GetProjectionForCheckVCode()
        //    {
        //        var projection = Projection
        //            .Include(x => x.ID)
        //            .Include(x => x.CouponID)
        //            .Include(nameof(CouponAffiliate.Verification))
        //            .Include(nameof(CouponAffiliate.PartTimeList))
        //            .Include(nameof(CouponAffiliate.ID))
        //            .Include(nameof(CouponAffiliate.PlatformRuleID))
        //            .Include(nameof(CouponAffiliate.Type))
        //            .Include(nameof(CouponAffiliate.Name))
        //            .Include(nameof(CouponAffiliate.Subtitle))
        //            .Include(nameof(CouponAffiliate.DPTList))
        //            .Include(nameof(CouponAffiliate.ConsumerHotline))
        //            .Include(nameof(CouponAffiliate.UseDesc))
        //            .Include(nameof(CouponAffiliate.DiscountAmount))
        //            .Include(nameof(CouponAffiliate.InsteadTime))
        //            .Include(nameof(CouponAffiliate.ReduceMoney))
        //            .Include(nameof(CouponAffiliate.Deductible))
        //            .Include(nameof(CouponAffiliate.ExchangeInfo))
        //            .Include(nameof(CouponAffiliate.YouHuiInfo))
        //            .Include(nameof(CouponAffiliate.InsteadMoney))
        //            .Include(nameof(CouponAffiliate.Subsidy))
        //            .Include(nameof(CouponAffiliate.IsAllApplyBusiness))
        //            .Include(nameof(CouponAffiliate.ApplyChannelList))
        //            .Include(nameof(CouponAffiliate.Desc));

        //        return projection;
        //    }
        //    #endregion

        //#region 备注字段处理
        ///// <summary>
        ///// 给备注字段赋值
        ///// </summary>
        ///// <param name="couponID"></param>
        ///// <param name="rn1"></param>
        ///// <param name="rn2"></param>
        ///// <param name="rn3"></param>
        ///// <param name="rn4"></param>
        ///// <returns></returns>
        //public async Task SetRemarkNode(long couponID, RemarkNode rn1, RemarkNode rn2 = null, RemarkNode rn3 = null, RemarkNode rn4 = null)
        //{
        //    var filter = Filter.Where(x => x.CouponID == couponID);
        //    var update = Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Remark1, rn1);
        //    if (rn2 != null)
        //    {
        //        update = update.Set(x => x.Remark2, rn2);
        //    }
        //    if (rn3 != null)
        //    {
        //        update = update.Set(x => x.Remark3, rn3);
        //    }
        //    if (rn4 != null)
        //    {
        //        update = update.Set(x => x.Remark4, rn4);
        //    }
        //    //剩下6个备注字段等有需要再加

        //    await UpdateOneAsync(filter, update);
        //}

        ///// <summary>
        ///// 回滚给备注字段的赋值
        ///// </summary>
        ///// <param name="couponIDs"></param>
        ///// <returns></returns>
        //public async Task CancelSetRemarkNode(IEnumerable<long> couponIDs)
        //{
        //    var filter = Filter.Where(x => couponIDs.Contains(x.CouponID));
        //    var update = Update.Set(x => x.UpdateTime, DateTime.Now)
        //        .Set(x => x.Remark1, null).Set(x => x.Remark2, null).Set(x => x.Remark3, null).Set(x => x.Remark4, null);

        //    await UpdateManyAsync(filter, update);
        //}
        //#endregion
    //}
}
