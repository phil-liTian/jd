using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    ///// <summary>
    ///// 微信修改审核状态任务仓储
    ///// </summary>
    //public class WXUpdateCheckStateTaskRepository : CardVoucherBaseRepositoryAsync_Mongo<WXUpdateCheckStateTask, string>
    //{
    //    #region 新增

    //    /// <summary>
    //    /// 新增
    //    /// </summary>
    //    /// <param name="wxucst"></param>
    //    /// <returns></returns>
    //    public System.Threading.Tasks.Task Add(WXUpdateCheckStateTask wxucst)
    //    {
    //        return this.InsertAsync(wxucst, writeConcern: WriteConcern.Acknowledged);
    //    }

    //    #endregion

    //    #region 获取任务

    //    /// <summary>
    //    /// 获取任务
    //    /// </summary>
    //    /// <param name="wxCardID">微信CardID</param>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public Task<WXUpdateCheckStateTask> GetTask(string wxCardID, long mallID)
    //    {
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(WXUpdateCheckStateTask.MallID), mallID),
    //            Filter.Eq(nameof(WXUpdateCheckStateTask.WXCardID), wxCardID));
    //        return this.GetAsync(filter);
    //    }

    //    #endregion

    //    #region 获取所有未完成的任务

    //    /// <summary>
    //    /// 获取所有未完成的任务
    //    /// </summary>
    //    /// <returns></returns>
    //    public Task<List<WXUpdateCheckStateTask>> GetNotCompletionTaskAll()
    //    {
    //        var filter = Filter.And(
    //            Filter.Eq(nameof(WXUpdateCheckStateTask.State), CompletionStatus.NotCompletion));
    //        return this.GetListAsync(filter: filter, limit: 1000);
    //    } 

    //    #endregion

    //    #region 完成任务

    //    /// <summary>
    //    /// 完成任务
    //    /// </summary>
    //    /// <param name="wxCardID">微信CardID</param>
    //    /// <param name="mallID">商场ID</param>
    //    /// <returns></returns>
    //    public System.Threading.Tasks.Task CompletionTask(string wxCardID, long mallID)
    //    {
    //        var filter = Filter.And(
    //           Filter.Eq(nameof(WXUpdateCheckStateTask.MallID), mallID),
    //           Filter.Eq(nameof(WXUpdateCheckStateTask.State), CompletionStatus.NotCompletion),
    //           Filter.Eq(nameof(WXUpdateCheckStateTask.WXCardID), wxCardID));
    //        var update = Update
    //            .Set(nameof(WXUpdateCheckStateTask.State), CompletionStatus.Completion)
    //            .Set(nameof(WXUpdateCheckStateTask.CompletionTime), DateTime.Now);
    //        return this.FindOneAndUpdateAsync(filter: filter, update: update);
    //    }

    //    #endregion
    //}
}
