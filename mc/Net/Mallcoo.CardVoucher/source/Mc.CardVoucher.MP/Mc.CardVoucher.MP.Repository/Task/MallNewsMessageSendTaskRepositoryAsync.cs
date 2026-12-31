using System;
using System.Collections.Generic;
 using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository
{
    //public class
    //    MallNewsMessageSendTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<MallNewsMessageSendTask, long>
    //{
    //    /// <summary>
    //    /// 分批次获取待处理的任务
    //    /// </summary>
    //    /// <param name="executeCount">最多重试次数</param>
    //    /// <param name="limit">每批次获取的任务数</param>
    //    /// <returns></returns>
    //    public async Task<List<MallNewsMessageSendTask>> GetWait(int executeCount, int limit)
    //    {
    //        var filter = Filter.Where(x => !x.IsProcess && x.ExecuteCount < executeCount);
    //        return await GetListAsync(filter: filter, limit: limit);
    //    }

    //    /// <summary>
    //    /// 完成指定任务
    //    /// </summary>
    //    /// <param name="task">任务实体</param>
    //    /// <returns></returns>
    //    public async Task FinishTask(MallNewsMessageSendTask task)
    //    {

    //        if (task == null)
    //        {
    //            return;
    //        }

    //        var filter = Filter.Where(x => x.ID == task.ID);
    //        var update = Update.Set(x => x.ExecuteCount, task.ExecuteCount)
    //            .Set(x => x.IsProcess, task.IsProcess)
    //            .Set(x => x.UpdateTime, task.UpdateTime).Set(x => x.Request, task.Request)
    //            .Set(x => x.Response, task.Response);
    //        await UpdateOneAsync(filter: filter, update: update);
    //    }
    //}
}
