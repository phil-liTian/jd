using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Entity;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 卡券用户信息补全任务
    /// </summary>
    [Obsolete("改为使用CouponUserComplementTaskRepository")]
    public class MakeCouponUserTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<MakeCouponUserTask, string>
    {
        ///// <summary>
        ///// 获取需要处理的任务
        ///// </summary>
        ///// <param name="executeCount">任务重试次数</param>
        ///// <param name="limit">一次获取的任务条数</param>
        ///// <returns></returns>
        //public async Task<List<MakeCouponUserTask>> GetMore(int executeCount, int limit)
        //{
        //    var filter = Filter.Where(x => !x.IsProcess && x.ExecuteCount < executeCount);
        //    return await GetListAsync(filter: filter, limit: limit);
        //}

        ///// <summary>
        ///// 变更指定的任务状态为已处理
        ///// </summary>
        ///// <param name="ids">任务主键集合</param>
        ///// <returns></returns>
        //public async System.Threading.Tasks.Task UpdateProcess(IEnumerable<long> ids)
        //{
        //    var filter = Filter.Where(x => ids.Contains(x.ID));
        //    var update = Update.Set(x => x.IsProcess, true)
        //        .Set(x => x.UpdateTime, DateTime.Now)
        //        .Set(x => x.Desc, "已处理")
        //        .Inc(x => x.ExecuteCount, 1);
        //    await UpdateManyAsync(filter: filter, update: update);
        //}
    }
}
