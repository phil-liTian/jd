using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.ElasticSearch;
using Nest;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券生命周期表 - es仓储
    /// </summary>
    public class CouponLifeCycleRepositoryAsync_ES : CardVoucherBaseRepositoryAsync_ES<CouponLifeCycle, string>
    {

        ///// <summary>
        ///// 获取指定商场-商户 下指定操作的分页列表
        ///// </summary>
        ///// <param name="mallID">猫酷商场ID</param>
        ///// <param name="shopID">猫酷商户ID</param>
        ///// <param name="changeType">操作类别</param>
        ///// <param name="pageSize">每页展示条数</param>
        ///// <param name="pageIndex">当前页码</param>
        ///// <returns></returns>
        //public async Task<List<CouponLifeCycle>> GetCancelUseList(long mallID, long shopID, CouponChangeType changeType, int pageSize, int pageIndex)
        //{
        //    QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(CouponLifeCycle.MallID), Value = mallID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CouponLifeCycle.ShopID), Value = shopID })
        //        && new QueryContainer(new TermQuery() { Field = nameof(CouponLifeCycle.ChangeType), Value = changeType });

        //    int skipCount = (pageIndex - 1) * pageSize;
        //    var resultTup = await base.GetListAsync(filterFunc: x => allQuery, limit: pageSize, skip: skipCount, sortExp: x => x.ChangeTime, sortType: SortOrder.Descending);
        //    return resultTup.Item2;
        //}

        ///// <summary>
        ///// 获取指定券的全部生命周期数据
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="cviID"></param>
        ///// <returns></returns>
        //public async Task<List<CouponLifeCycle>> GetListByCVIID(long mallID, long cviID)
        //{
        //    //var result = await base.GetListAsync(x => x.Term(m => m.Field(n => n.MallID).Value(mallID)));
        //    //var result = await base.GetListAsync(x => x.Term(m => m.Field(n => n.MallID == mallID && n.CardVoucherInfoID == cviID)));
        //    //TODO 暂时只能用小写
        //    //var result = await base.GetListAsync(x => x.Term(m => m.Field("mallid").Value(mallID)) && x.Term( m => m.Field("cviid").Value(16168504)));
        //    //var result = await base.GetListAsync(x => x.MallID == mallID && x.CardVoucherInfoID == cviID);
        //    //var result = await base.GetListAsync(x => x.MallID == 10008 && x.CardVoucherInfoID == 16168504);

        //    var result = await base.GetListAsync(filterFunc: x => x.Term(m => m.Field(nameof(CouponLifeCycle.MallID)).Value(mallID)) && x.Term(m => m.Field(nameof(CardVoucherInfo.CVIID)).Value(cviID)), limit: 50);


        //    //用ID排序会无法查询数据
        //    //var result = await base.GetListAsync(filterFunc: x => x.Term(m => m.Field("MallID").Value(10008)),sortExp:y => y.ID, sortType: Nest.SortOrder.Descending);
        //    //var result = await base.GetListAsync(filterFunc: x => x.Term(m => m.Field("MallID").Value(10026)));
        //    //var result = base.GetList(filterFunc: x => x.Term(m => m.Field("MallID").Value(10008)) && x.Term(m => m.Field("CVIID").Value(16168504)));


        //    return result.Item2;
        //}
    }
}
