using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Repository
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
        /// <param name="overdueTime">过期时间</param>
        /// <param name="mallIDList">商场ID集合</param>
        /// <param name="limit">每批次获取的条数</param>
        /// <returns></returns>
        public async Task<List<CouponExpireTask>> GetPending(DateTime overdueTime, List<long> mallIDList, int limit)
        {
            var filter = Filter.Where(x => x.OverdueTime >= overdueTime && mallIDList.Contains(x.MallID));
            return await GetListAsync(filter: filter, limit: limit);
        }
        #endregion

        /// <summary>
        /// 批量变更过期时间
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="newOverdueTime">新的过期时间</param>
        /// <returns></returns>
        public async Task BatchUpdateExpireTime(IEnumerable<long> ids, DateTime newOverdueTime)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.OverdueTime, newOverdueTime)
                .Set(x => x.OverdueTimeFormat, int.Parse(newOverdueTime.ToString("yyyyMMdd")))
                .Set(x => x.Desc, "新城刷券有效期")
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
