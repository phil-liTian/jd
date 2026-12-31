using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    /// <summary>
    /// 已发券删除任务 异步仓储
    /// </summary>
    public class SendAbandonedTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendAbandonedTask, string>
    {
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<SendAbandonedTask>> GetBatchWait(int limit)
        {
            var filter = Filter.Where(x => true);
            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 完成任务（删除一批指定ID的数据）
        /// </summary>
        /// <param name="ids">任务ID集合</param>
        /// <returns></returns>
        public async Task Finish(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            await DeleteManyAsync(filter);
        }
    }
}
