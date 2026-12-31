using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 卡券待补全用户信息任务表 - 异步仓储
    /// </summary>
    public class CouponUserComplementTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUserComplementTask, long>
    {
        /// <summary>
        /// 获取一条最新的需要处理的任务
        /// </summary>
        /// <returns></returns>
        public async Task<CouponUserComplementTask> GetPending_LatestOne()
        {
            return await GetAsync(null,sort: Sort.Descending(x => x.ID));
        }

        /// <summary>
        /// 获取需要处理的任务
        /// </summary>
        /// <param name="id">当前批次的最大ID</param>
        /// <param name="limit">每页获取条数</param>
        /// <returns></returns>
        public async Task<List<CouponUserComplementTask>> GetPending(long id, int limit)
        {
            var filter = Filter.Where(x => x.ID > id);
            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 变更指定的任务状态为已处理
        /// </summary>
        /// <param name="ids">任务主键集合</param>
        /// <returns></returns>
        public async Task UpdateProcess(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Desc, "已处理")
                .Inc(x => x.ExecuteCount, 1);
            await UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 批量新增待补全用户信息任务
        /// </summary>
        /// <param name="couponUserComplementTasks">待补全用户信息任务实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponUserComplementTask> couponUserComplementTasks)
        {
            await InsertBatchAsync(couponUserComplementTasks);
        }
    }
}
