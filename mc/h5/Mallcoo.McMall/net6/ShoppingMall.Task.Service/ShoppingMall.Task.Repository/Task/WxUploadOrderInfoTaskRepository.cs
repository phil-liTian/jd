using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 微信发货信息录入任务
    /// </summary>
    public class WxUploadOrderInfoTaskRepository : ShoppingMallBaseRepository_Mongo<WxUploadOrderInfoTask, long>
    {
        /// <summary>
        /// 获取待执行的任务
        /// </summary>
        /// <param name="maxExecute"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<WxUploadOrderInfoTask>> GetListAsync(int maxExecute, int limit)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(x => now > x.ExecuteTime && x.ExecuteCount < maxExecute && (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.ExecuteFail));
            var sort = Sort.Ascending(x => x.ExecuteTime);
            var list = await GetListAsync(filter: filter, sort: sort, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
            if (list.Count == 0)
            {
                return list;
            }
            var idList = list.Select(x => x.ID).ToList();
            await UpdateManyAsync(x => idList.Contains(x.ID), x => x.Set(t => t.ExecuteStatus, ExecuteStatusEnum.Executing).Inc(t => t.ExecuteCount, 1));
            return list;
        }

        /// <summary>
        /// 任务状态变更
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        /// <param name="nextExecuteTime"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task FinishTask(long id, ExecuteStatusEnum executeStatus, string msg, DateTime? nextExecuteTime = null)
        {
            var update = Update.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.Message, msg);
            if (nextExecuteTime.HasValue)
            {
                update = update.Set(t => t.ExecuteTime, nextExecuteTime.Value);
            }
            var filter = Filter.Where(x => x.ID == id);
            await UpdateOneAsync(filter: filter, update: update);
        }

    }
}
