using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Repository
{
    ///// <summary>
    ///// 卡券信息-异步仓储
    ///// </summary>
    //public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    //{
    //    #region 初始化

    //    /// <summary>
    //    /// 表名
    //    /// </summary>
    //    private const string TableName = nameof(CardVoucherInfo);

    //    #endregion

    //    #region 根据三级渠道ID集合，获取其对应的券信息集合
    //    /// <summary>
    //    /// 根据三级渠道ID集合，获取其对应的券信息集合
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="userID">用户ID</param>
    //    /// <param name="businessIDList">渠道ID集合</param>
    //    /// <returns></returns>
    //    public async Task<List<CardVoucherInfo>> GetListByBusinessIDs(long mallID, long userID, List<string> businessIDList)
    //    {
    //        var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && businessIDList.Contains(x.BussinessID));
    //        var projection = Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID).Include(x => x.Name).Include(x => x.BussinessID)
    //            .Include(x => x.VCode).Include(x => x.EnableTime).Include(x => x.OverdueTime).Include(x => x.UseState).Include(x => x.State)
    //            .Include(x => x.OperatorTime);

    //        return await base.GetListAsync(filter: filter, projection: projection);
    //    }
    //    #endregion

    //    #region 我的券包列表查询

    //    /// <summary>
    //    /// 我的券包列表查询
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<CardVoucherInfo>, long>> GetMyCouponList(MyCouponListParam param)
    //    {
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(CardVoucherInfo.MallID), param.MallID),
    //            Filter.Eq(nameof(CardVoucherInfo.UserID), param.UserID),
    //            Filter.Eq(nameof(CardVoucherInfo.State), param.State),
    //            Filter.Eq(nameof(CardVoucherInfo.ReceiveState), param.ReceiveState));

    //        #region 券状态

    //        //正常状态的券
    //        if (param.UseState == 1)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherInfo.UseState), UseCouponState.Normal));
    //        }
    //        //非正常状态的券
    //        else if (param.UseState == 2)
    //        {
    //            filter = Filter.And(filter, Filter.Ne(nameof(CardVoucherInfo.UseState), UseCouponState.Normal));
    //        }

    //        //if (param.UseState > 0)
    //        //{
    //        //    filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherInfo.UseState), param.UseState));
    //        //}

    //        #endregion

    //        #region 券类型

    //        //券类型
    //        if (param.Type > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Eq(nameof(CardVoucherInfo.Type), param.Type));
    //        }

    //        #endregion

    //        #region 过期时间

    //        if (param.VerdueTimeBegin > DateTime.MinValue)
    //        {
    //            filter = Filter.And(filter, Filter.Gte(nameof(CardVoucherInfo.OverdueTime), param.VerdueTimeBegin));
    //        }
    //        if (param.VerdueTimeEnd > DateTime.MinValue)
    //        {
    //            filter = Filter.And(filter, Filter.Lte(nameof(CardVoucherInfo.OverdueTime), param.VerdueTimeEnd));
    //        }

    //        #endregion

    //        //查询当前条件下数据的数量
    //        long count = await this.CountAsync(filter: filter);

    //        #region 分页查询条件

    //        if (param.MinID == 0)
    //        {
    //            filter = Filter.And(filter, Filter.Gt(nameof(CardVoucherInfo.ID), param.MinID));
    //        }
    //        else if (param.MinID > 0)
    //        {
    //            filter = Filter.And(filter, Filter.Lt(nameof(CardVoucherInfo.ID), param.MinID));
    //        }

    //        #endregion

    //        //获取原始数据
    //        var dataList = await this.GetListAsync(filter: filter, limit: param.PageSize, sort: Sort.Descending(p => p.ID));

    //        return new Tuple<List<CardVoucherInfo>, long>(dataList, count);
    //    }
    //    #endregion
    //}
}
