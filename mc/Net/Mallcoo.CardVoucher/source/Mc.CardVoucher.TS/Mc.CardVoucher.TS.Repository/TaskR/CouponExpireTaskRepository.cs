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
    /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
    /// </summary>
    public class CouponExpireTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponExpireTask, long>
    {
        #region 获取一批待处理的任务
        /// <summary>
        /// 获取一批待处理的任务
        /// </summary>
        /// <param name="pageSize">当前页码</param>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="limit">每批次获取的条数</param>
        /// <returns></returns>
        public async Task<List<CouponExpireTask>> GetPending(DateTime overdueTime, int pageSize, int limit)
        {
            //var filter = Filter.Where(x => mallIDList.Contains(x.MallID) && x.ID > id && x.OverdueTime <= overdueTime);
            //不只查询当天的原因是：如果任务因为某些原因停止了一会儿，再运行时就没法过期昨天的卡券了，或者在数天前应该要过期但不能过期的、现在又可以过期的卡券
            //var overdueTimeFormat = int.Parse(overdueTime.ToString("yyyyMMdd"));
            //var filter = Filter.Where(x => mallIDList.Contains(x.MallID) && x.OverdueTimeFormat == overdueTimeFormat && x.ID > id && x.OverdueTime <= overdueTime);

            var filter = Filter.Where(x => x.OverdueTime <= overdueTime);
            //var sort = Sort.Ascending(x => x.OverdueTime);
            var skipCount = (pageSize - 1) * limit;
            return await GetListAsync(filter: filter, limit: limit, skip: skipCount);
        }
        /// <summary>
        /// 获取一批待处理的任务（限制发券业务ID）
        /// </summary>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="picids">发券业务ID列表</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="limit">每批次获取的条数</param>
        /// <returns></returns>
        public async Task<List<CouponExpireTask>> GetPending(DateTime overdueTime, List<long> picids, int pageIndex, int limit)
        {
            var filter = Filter.Where(x => x.OverdueTime <= overdueTime && picids.Contains(x.PICID));
            //var sort = Sort.Ascending(x => x.OverdueTime);
            var skipCount = (pageIndex - 1) * limit;
            return await GetListAsync(filter: filter, limit: limit, skip: skipCount);
        }
        #endregion

        #region 将执行成功的任务删除
        /// <summary>
        /// 将执行成功的任务删除
        /// </summary>
        /// <param name="ids">任务ID集合</param>
        /// <returns></returns>
        public async Task DeleteByIDs(List<long> ids)
        {
            await DeleteManyAsync(x => ids.Contains(x.ID));
        }
        #endregion

        #region 处理任务执行情况
        /// <summary>
        /// 处理任务执行情况
        /// </summary>
        /// <param name="ids">任务ID集合</param>
        /// <returns></returns>
        public async Task UpdateProcessed(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Desc, "暂时无法过期对应卡券")
                .Inc(x => x.ExecuteCount, 1);
            await UpdateManyAsync(filter: filter, update: update);
        }
        #endregion
    }
}
