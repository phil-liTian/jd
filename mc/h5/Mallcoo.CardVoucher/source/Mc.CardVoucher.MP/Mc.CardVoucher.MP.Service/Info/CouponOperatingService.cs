using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    ///// <summary>
    ///// 卡券状态变更信息
    ///// </summary>
    //public class CouponOperatingService
    //{
    //    /// <summary>
    //    /// 卡券状态变更信息-异步仓储
    //    /// </summary>
    //    private CouponOperatingRepositoryAsync copRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CouponOperatingRepositoryAsync>(); }
    //    }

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
    //    public async Task<Tuple<List<CouponOperating>, long>> GetList_Async(long mallId, string cvrName, string vcode, long cviid, CouponChangeType changeType, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 10)
    //    {
    //        return await copRepAsync.GetList_Async(mallId: mallId, cvrName: cvrName, vcode: vcode, cviid: cviid, changeType: changeType, startDate: startDate, endDate: endDate, pageIndex: pageIndex, pageSize: pageSize);
    //    }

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
    //        return await copRepAsync.GetListByVCode(mallId: mallId, vcode: vcode, pageIndex: pageIndex, pageSize: pageSize);
    //    }

    //}
}
