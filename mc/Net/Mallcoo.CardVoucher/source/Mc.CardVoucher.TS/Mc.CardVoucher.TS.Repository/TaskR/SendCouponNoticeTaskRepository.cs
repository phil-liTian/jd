using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    /// <summary>
    /// 领取通知 任务-异步仓储
    /// </summary>
    public class SendCouponNoticeTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponNoticeTask, string>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entitys">实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<SendCouponNoticeTask> entitys)
        {
            await InsertBatchAsync(entitys);
        }

        /// <summary>
        /// 获取该任务表中所有不重复的MallID
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMallID()
        {
            return await DistinctAsync<long>(x => x.MallID, null);
        }

        /// <summary>
        /// 获取一批需要处理的任务
        /// </summary>
        /// <param name="executeCount">最大执行次数</param>
        /// <param name="limit">一次获取的任务条数</param>
        /// <returns></returns>
        public async Task<List<SendCouponNoticeTask>> GetWait(List<long> mallIDList, int executeCount, int limit)
        {
            //var nowTime = DateTime.Now;
            //var list = await GetListAsync(x => mallIDList.Contains(x.MallID) && !x.IsProcess && x.ExecuteCount < executeCount
            //&& (!x.IsLock || (x.IsLock && x.LockTime <= nowTime.AddSeconds(-120))));

            //#region 将查询出来的数据全部锁住，防止重复处理
            //if (list != null && list.Count > 0)
            //{
            //    var ids = list.Select(x => x.ID);
            //    var updateFilter = Filter.Where(x => ids.Contains(x.ID));
            //    var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, nowTime);
            //    await UpdateManyAsync(filter: updateFilter, update: update);
            //}
            //#endregion

            var list = await GetListAsync(x => mallIDList.Contains(x.MallID) && !x.IsProcess && x.ExecuteCount < executeCount, limit: limit);

            return list;
        }

        /// <summary>
        /// 更新一条任务执行信息
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task UpdateTask(SendCouponNoticeTask entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.IsProcess, entity.IsProcess).Inc(x => x.ExecuteCount, 1).Set(x => x.Request, entity.Request)
                .Set(x => x.Response, entity.Response).Set(x => x.IsLock, entity.IsLock).Set(x => x.UpdateTime, entity.UpdateTime);
            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 删除一条指定任务（一般在任务执行完后，不用再次执行时操作）
        /// </summary>
        /// <param name="taskID">任务主键ID</param>
        /// <returns></returns>
        public async Task DeleteTask(string taskID)
        {
            await DeleteOneAsync(x => x.ID == taskID);
        }
    }
}
