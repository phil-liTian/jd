//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.Enum;
//using Mc.CardVoucher.Repository.Mongo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using MongoDB.Driver;
//using Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon;

namespace Mc.CardVoucher.MP.Repository.OpenPlatform
{
    ///// <summary>
    ///// 券信息-异步仓储【开放平台专用】
    ///// </summary>
    //public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    //{
    //    #region 获取当前用户下状态正常的券【返回部分参数】

    //    /// <summary>
    //    /// 获取当前用户下状态正常的券【返回部分参数】
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <param name="cvrIDList">券模板ID集合</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<CardVoucherInfo>, long>> GetByUserList(GetCouponByUserAndShopParam param, List<long> cvrIDList)
    //    {
    //        #region 生成查询条件

    //        var filter = Filter.And(
    //                Filter.Eq(nameof(CardVoucherInfo.MallID), param.MallID),
    //                Filter.Eq(nameof(CardVoucherInfo.UserID), param.UserID),
    //                Filter.In(nameof(CardVoucherRule.CVRID), cvrIDList),
    //                Filter.Eq(nameof(CardVoucherInfo.UseState), UseCouponState.Normal),
    //                Filter.Eq(nameof(CardVoucherInfo.State), State.Normal),
    //                Filter.Eq(nameof(CardVoucherInfo.ReceiveState), ReceiveState.Receive));

    //        if (param.Type != CardVoucherType.None)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherInfo.Type), param.Type));
    //        }

    //        #endregion

    //        //查询当前条件下数据的数量
    //        long count = await this.CountAsync(filter: filter);

    //        #region 补充分页查询条件

    //        if (param.MinID == 0)
    //        {
    //            filter = Filter.And(filter, Filter.Gt(nameof(CardVoucherInfo.ID), param.MinID));
    //        }
    //        else if (param.MinID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Lt(nameof(CardVoucherInfo.ID), param.MinID));
    //        }

    //        #endregion

    //        #region 设置返回字段

    //        var projection = Projection
    //                .Include(nameof(CardVoucherInfo.ID))
    //                .Include(nameof(CardVoucherInfo.MallID))
    //                .Include(nameof(CardVoucherRule.CVRID))
    //                .Include(nameof(CardVoucherInfo.UserID))
    //                .Include(nameof(CardVoucherInfo.EnableTime))
    //                .Include(nameof(CardVoucherInfo.OverdueTime))
    //                .Include(nameof(CardVoucherInfo.VCode));

    //        #endregion

    //        var dataList = await this.GetListAsync(filter: filter, limit: param.PageSize, sort: Sort.Descending(p => p.CreateTime), projection: projection);

    //        return new Tuple<List<CardVoucherInfo>, long>(dataList, count);
    //    }

    //    #endregion

    //    #region 获取券信息【返回部分参数】

    //    /// <summary>
    //    /// 获取券信息【返回部分参数】
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public Task<CardVoucherInfo> GetByMallIDAndVCode(GetCouponByVCodeParam param)
    //    {
    //        var filter = Filter.And(
    //                Filter.Eq(nameof(CardVoucherInfo.MallID), param.MallID),
    //                Filter.Eq(nameof(CardVoucherInfo.VCode), param.VCode));

    //        var projection = Projection
    //                .Include(nameof(CardVoucherInfo.ID))
    //                .Include(nameof(CardVoucherInfo.MallID))
    //                .Include(nameof(CardVoucherRule.CVRID))
    //                .Include(nameof(CardVoucherInfo.UserID))
    //                .Include(nameof(CardVoucherInfo.EnableTime))
    //                .Include(nameof(CardVoucherInfo.OverdueTime))
    //                .Include(nameof(CardVoucherInfo.VCode))
    //                .Include(nameof(CardVoucherInfo.ReceiveState))
    //                .Include(nameof(CardVoucherInfo.UseState))
    //                .Include(nameof(CardVoucherInfo.State))
    //                .Include(nameof(CardVoucherInfo.OperatorTime));

    //        return this.GetAsync(filter, projection);
    //    } 

    //    #endregion
    //}
}
