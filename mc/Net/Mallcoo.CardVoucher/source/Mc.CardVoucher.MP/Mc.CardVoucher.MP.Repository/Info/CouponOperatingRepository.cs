//using Mc.CardVoucher.Entity;
//using Mc.CardVoucher.Enum;
//using Mc.CardVoucher.Repository.Mongo;
//using MongoDB.Driver;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 券状态变更记录表-异步仓储
    ///// </summary>
    //[Obsolete("暂时不能使用", true)]
    //public class CouponOperatingRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponOperating, string>
    //{
    //    #region 列表查询
    //    /// <summary>
    //    /// 列表查询
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="cvrName">卡券名称</param>
    //    /// <param name="vcode">券码</param>
    //    /// <param name="cviid">券ID</param>
    //    /// <param name="changeType">变更类型</param>
    //    /// <param name="startDate">变更开始时间</param>
    //    /// <param name="endDate">变更结束时间</param>
    //    /// <param name="pageIndex">第几页</param>
    //    /// <param name="pageSize">每页数据</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<CouponOperating>,long>> GetList_Async(long mallId,string cvrName,string vcode,long cviid, CouponChangeType? changeType,DateTime? startDate,DateTime? endDate,int pageIndex=1,int pageSize=10)
    //    {
    //        var filter = Filter.Eq(nameof(CouponOperating.MallID), mallId);
    //        //if (!string.IsNullOrEmpty(cvrName))
    //        //{
    //        //    filter = filter & Filter.Eq(nameof(CouponOperating.RuleName), cvrName);
    //        //}
    //        if (!string.IsNullOrEmpty(vcode))
    //        {
    //            filter = filter & Filter.Eq(nameof(CouponOperating.CardVoucherInfoID), cviid);
    //        }
    //        if (changeType.HasValue && changeType.Value>0)
    //        {
    //            filter = filter & Filter.Eq(nameof(CouponOperating.ChangeType), changeType.Value);
    //        }
    //        if (startDate.HasValue)
    //        {
    //            filter = filter & Filter.Gte(nameof(CouponOperating.ChangeTime), startDate.Value);
    //        }
    //        if (endDate.HasValue)
    //        {
    //            filter = filter & Filter.Lt(nameof(CouponOperating.ChangeTime), endDate.Value.AddSeconds(1));
    //        }

    //        long count = await base.CountAsync(filter);
    //        int _skip = (pageIndex - 1) * pageSize;
    //        var list = await GetListAsync(filter: filter, sort: Sort.Descending(nameof(CouponOperating.ChangeTime)), limit: pageSize, skip: _skip);

    //        return new Tuple<List<CouponOperating>, long>(item1: list, item2: count);
    //    }

    //    #endregion

    //    /// <summary>
    //    /// 根据VCode查询
    //    /// </summary>
    //    /// <param name="mallId">商场ID</param>
    //    /// <param name="vcode">券码</param>
    //    /// <param name="pageIndex">第几页</param>
    //    /// <param name="pageSize">每页数据</param>
    //    /// <returns></returns>
    //    public async Task<Tuple<List<CouponOperating>, long>> GetListByVCode(long mallId, string vcode, int pageIndex = 1, int pageSize = 10)
    //    {
    //        var filter = Filter.Eq(nameof(CouponOperating.MallID), mallId);
    //        //& Filter.Eq(nameof(CouponOperating.VCode),vcode);
    //        int _skip = (pageIndex - 1) * pageSize;
    //        long count = await base.CountAsync(filter);
    //        var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), skip: _skip, limit: pageSize);
    //        return new Tuple<List<CouponOperating>, long>(list, count);
    //    }

    //    #region 查询被撤销核销次数
    //    /// <summary>
    //    /// 查询被撤销核销次数
    //    /// </summary>
    //    /// <param name="mallID">商场ID</param>
    //    /// <param name="vcode">券码</param>
    //    /// <returns></returns>
    //    public async Task<long> GetCountByMallIDAVCode(long mallID,string vcode)
    //    {
    //        var filter = Filter.Eq(nameof(CouponOperating.MallID), mallID)
    //            //& Filter.Eq(nameof(CouponOperating.VCode), vcode) 
    //            & Filter.Eq(nameof(CouponOperating.ChangeType), CouponChangeType.CancelVerification);
    //        return await base.CountAsync(filter);

    //    }

    //    #endregion 


    //    public async Task<List<CouponOperating>> GetCouponOperatingList()
    //    {
    //        var filter = Filter.And(
    //             Filter.Exists(nameof(CouponOperating.CardVoucherRuleID), false)
    //             );

    //        var list = await this.GetListAsync(filter, limit: 500, skip: 0, sort: Sort.Descending(x => x.ID));

    //        return list;
    //    }

    //    /// <summary>
    //    /// 填充券操作的记录
    //    /// </summary>
    //    /// <param name="co"></param>
    //    /// <returns></returns>
    //    public async Task UpdateCoupon(CouponOperating co)
    //    {
    //        var filter = Filter.And(Filter.Eq(nameof(CouponOperating.ID), co.ID));

    //        var update = Update.Set(nameof(CouponOperating.CardVoucherRuleID), co.CardVoucherRuleID);
    //            //.Set(nameof(CouponOperating.RuleName), co.RuleName)
    //            //.Set(nameof(CouponOperating.Type), co.Type);

    //        await this.UpdateOneAsync(filter: filter, update: update);
    //    }
    //}
}
