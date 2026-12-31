using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 订单自动过期任务表 - 异步仓储
    /// </summary>
    public class OrderExpireTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderExpireTask, string>
    {
        /// <summary>
        /// 获取指定条数待过期任务的订单
        /// </summary>
        /// <param name="limit">指定条数</param>
        /// <returns></returns>
        public async Task<List<OrderExpireTask>> GetListByExpire(int limit)
        {
            return await base.GetListAsync(x => x.ExpireTime <= DateTime.Now, limit: limit);
        }

        /// <summary>
        /// 订单过期任务完成（完成后直接删除任务）
        /// </summary>
        /// <param name="ids">订单过期任务ID集合</param>
        /// <returns></returns>
        public async Task TaskComplete(List<string> ids)
        {
            await base.DeleteManyAsync(x => ids.Contains(x.ID));
        }
    }
}
