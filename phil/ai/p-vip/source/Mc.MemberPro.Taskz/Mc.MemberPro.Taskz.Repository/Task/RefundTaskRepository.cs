using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 退款任务表仓储
    /// </summary>
    public class RefundTaskRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<RefundTask, string>
    {
        /// <summary>
        /// 找到一条待处理任务
        /// </summary>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<RefundTask> FindOneWait(int maxCount)
        {
            //获取最近2天内、还需要执行的任务（只所以用UpdateTime来分隔，是因为后台有重试逻辑，会变更UpdateTime）
            var filter = Filter.Where(x => x.UpdateTime >= DateTime.Now.AddDays(-2) && x.ExecuteStatus != TaskExecuteStatus.Success && x.Count < maxCount
            && x.LockTime < DateTime.Now.AddMinutes(-2));
            var update = Update.Inc(x => x.Count, 1).Set(x => x.IsLock, true).Set(x => x.LockTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="executeStatus">任务执行结果</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        private async Task Finish(string id, TaskExecuteStatus executeStatus, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ExecuteStatus, executeStatus)
                .Set(x => x.IsLock, false).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 任务执行成功
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        public async Task Success(string id, string desc)
        {
            await Finish(id, TaskExecuteStatus.Success, desc);
        }

        /// <summary>
        /// 任务执行失败
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="desc">备注</param>
        /// <returns></returns>
        public async Task Fail(string id, string desc)
        {
            await Finish(id, TaskExecuteStatus.Fail, desc);
        }
    }
}
