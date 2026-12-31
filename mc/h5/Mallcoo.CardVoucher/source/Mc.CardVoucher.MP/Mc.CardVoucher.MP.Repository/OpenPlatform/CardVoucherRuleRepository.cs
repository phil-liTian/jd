//using Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon;
//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.Repository.Mongo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.OpenPlatform
{
    ///// <summary>
    ///// 券模板信息-异步仓储【开放平台专用】
    ///// </summary>
    //public class CardVoucherRuleRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<CardVoucherRule, long>
    //{
    //    #region 获取券模板【返回部分参数】

    //    /// <summary>
    //    /// 获取券模板【返回部分参数】
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public Task<List<CardVoucherRule>> GetByMallIDAndShopID(GetCouponByUserAndShopParam param)
    //    {
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(CardVoucherRule.MallID), param.MallID));

    //        if (param.ShopID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.JoinShopList) + "." + nameof(JoinShop.ID), param.ShopID));
    //        }

    //        if(param.Type != Enum.CardVoucherType.None)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.Type), param.Type));
    //        }

    //        var projection = Projection
    //            .Include(nameof(CardVoucherRule.ID))
    //            .Include(nameof(CardVoucherRule.Name))
    //            .Include(nameof(CardVoucherRule.Subtitle))
    //            .Include(nameof(CardVoucherRule.PartTimeList))
    //            .Include(nameof(CardVoucherRule.DPTList))
    //            .Include(nameof(CardVoucherRule.Type))
    //            .Include(nameof(CardVoucherRule.Deductible))
    //            .Include(nameof(CardVoucherRule.DiscountAmount))
    //            .Include(nameof(CardVoucherRule.InsteadMoney))
    //            .Include(nameof(CardVoucherRule.InsteadTime))
    //            .Include(nameof(CardVoucherRule.PartTimeList))
    //            .Include(nameof(CardVoucherRule.YouHuiInfo))
    //            .Include(nameof(CardVoucherRule.ReduceMoney))
    //            .Include(nameof(CardVoucherRule.ExchangeInfo))
    //            .Include(nameof(CardVoucherRule.Desc));

    //        return this.GetListAsync(filter, projection);
    //    }

    //    #endregion

    //    #region 获取券模板【返回部分参数】

    //    /// <summary>
    //    /// 获取券模板【返回部分参数】
    //    /// </summary>
    //    /// <param name="cvrID">券模板ID[必填]</param>
    //    /// <param name="shopID">商户ID[选填]</param>
    //    /// <returns></returns>
    //    public Task<CardVoucherRule> Get(long cvrID, long shopID)
    //    {
    //        var filter = Filter.Eq(nameof(CardVoucherRule.ID), cvrID);
    //        if (shopID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherRule.JoinShopList) + "." + nameof(JoinShop.ID), shopID));
    //        }

    //        var projection = Projection
    //            .Include(nameof(CardVoucherRule.ID))
    //            .Include(nameof(CardVoucherRule.Name))
    //            .Include(nameof(CardVoucherRule.Subtitle))
    //            .Include(nameof(CardVoucherRule.PartTimeList))
    //            .Include(nameof(CardVoucherRule.DPTList))
    //            .Include(nameof(CardVoucherRule.Type))
    //            .Include(nameof(CardVoucherRule.Deductible))
    //            .Include(nameof(CardVoucherRule.ExchangeInfo))
    //            .Include(nameof(CardVoucherRule.DiscountAmount))
    //            .Include(nameof(CardVoucherRule.InsteadMoney))
    //            .Include(nameof(CardVoucherRule.InsteadTime))
    //            .Include(nameof(CardVoucherRule.PartTimeList))
    //            .Include(nameof(CardVoucherRule.YouHuiInfo))
    //            .Include(nameof(CardVoucherRule.ReduceMoney))
    //            .Include(nameof(CardVoucherRule.Desc));

    //        return this.GetAsync(filter, projection);
    //    }

    //    #endregion
    //}
}
