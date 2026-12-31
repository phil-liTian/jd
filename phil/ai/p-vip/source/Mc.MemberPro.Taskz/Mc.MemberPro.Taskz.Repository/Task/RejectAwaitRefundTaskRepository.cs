using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 驳回退款审核任务表
    /// </summary>
    public class RejectAwaitRefundTaskRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<RejectAwaitRefundTask, string>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<RejectAwaitRefundTask> entityList)
        {
            await InsertBatchAsync(entityList);
        }

        /// <summary>
        /// 等待处理的任务状态集合
        /// </summary>
        private readonly List<TaskExecuteStatus> waitExecuteStatusList = new List<TaskExecuteStatus>() { TaskExecuteStatus.Waiting, TaskExecuteStatus.Fail };
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="maxCount">任务最大执行次数</param>
        /// <param name="limit">获取的任务数量</param>
        /// <returns></returns>
        public async Task<List<RejectAwaitRefundTask>> GetListWait(int maxCount, int limit)
        {
            var filter = Filter.Where(x => x.UpdateTime >= DateTime.Now.AddDays(-2) && x.UpdateTime <= DateTime.Now.AddSeconds(-10)
            && x.Count < maxCount && waitExecuteStatusList.Contains(x.ExecuteStatus));

            return await GetListAsync(filter, limit: limit);
        }

        #region 完成任务
        /// <summary>
        /// 批量完成指定任务
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <param name="executeStatus">任务执行状态</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        public async Task FinishBatch(IEnumerable<string> ids, TaskExecuteStatus executeStatus, string desc)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = GetFinishUpdate(executeStatus, desc);

            await UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 完成指定任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="executeStatus">任务执行状态</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        public async Task Finish(string id, TaskExecuteStatus executeStatus, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = GetFinishUpdate(executeStatus, desc);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取结束任务的Update对象
        /// </summary>
        /// <param name="executeStatus">任务执行状态</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        private UpdateDefinition<RejectAwaitRefundTask> GetFinishUpdate(TaskExecuteStatus executeStatus, string desc)
        {
            return Update.Set(x => x.ExecuteStatus, executeStatus).Set(x => x.Desc, desc)
                .Inc(x => x.Count, 1).Set(x => x.UpdateTime, DateTime.Now);
        }
        #endregion
    }
}
