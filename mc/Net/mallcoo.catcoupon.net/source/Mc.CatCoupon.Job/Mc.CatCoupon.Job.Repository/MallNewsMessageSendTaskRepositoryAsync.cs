using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job.Repository
{

    [DependencyIoc(typeof(MallNewsMessageSendTaskRepositoryAsync))]
    public class  MallNewsMessageSendTaskRepositoryAsync : CatCouponBaseRepositoryAsync_Mongo<MallNewsMessageSendTask, long>
    {
        /// <summary>
        /// 分批次获取待处理的任务
        /// </summary>
        /// <param name="executeCount">最多重试次数</param>
        /// <param name="limit">每批次获取的任务数</param>
        /// <returns></returns>
        public async Task<List<MallNewsMessageSendTask>> GetWait(int executeCount, int limit)
        {
            var beginTime = DateTime.Now.AddHours(-10);
            var endTime = DateTime.Now;
            var filter = Filter.Gte(nameof(MallNewsMessageSendTask.CreateTime), beginTime) &
                         Filter.Lte(nameof(MallNewsMessageSendTask.CreateTime), endTime) &
                         Filter.Eq(nameof(MallNewsMessageSendTask.IsProcess), false) &
                         Filter.Lt(nameof(MallNewsMessageSendTask.ExecuteCount), executeCount);
            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 原子性设置任务执行
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> SetTaskProcessed(long id)
        {
            var filter = Filter.Eq(nameof(MallNewsMessageSendTask.ID), id)
                         & Filter.Eq(nameof(MallNewsMessageSendTask.IsProcess), false);
            var update = Update.Set(nameof(MallNewsMessageSendTask.IsProcess), true);
            var mallNewsMessageSendTask = await this.FindOneAndUpdateAsync(filter,update);
            return mallNewsMessageSendTask != null;
        }


        /// <summary>
        /// 完成指定任务
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <returns></returns>
        public async Task FinishTask(MallNewsMessageSendTask task)
        {
            if (task == null)
            {
                return;
            }

            var filter = Filter.Where(x => x.ID == task.ID);
            var update = Update.Set(x => x.ExecuteCount, task.ExecuteCount)
                .Set(x => x.UpdateTime, task.UpdateTime).Set(x => x.Request, task.Request)
                .Set(x => x.Response, task.Response);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}
