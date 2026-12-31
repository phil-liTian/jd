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
    /// 券模板变更适用商场任务 - 异步仓储
    /// </summary>
    public class RuleEditJoinPartTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<RuleEditJoinPartTask, string>
    {
        #region 获取一批待执行的任务
        /// <summary>
        /// 获取一批待执行的任务
        /// </summary>
        /// <param name="limit">获取的数据条数</param>
        /// <returns></returns>
        public async Task<List<RuleEditJoinPartTask>> GetWait(int limit)
        {
            var filter = Filter.Where(x => x.CVRID >= 0);
            return await GetListAsync(filter: filter, limit: limit);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns></returns>
        public async Task Finish(string id)
        {
            await DeleteOneAsync(x => x.ID == id);
        }
        #endregion
    }
}
