using Mc.Incentive.Entity.Other;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Other
{
    /// <summary>
    /// 库存回滚任务表-异步仓储
    /// </summary>
    public class InventoryRollbackTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<InventoryRollbackTask, string>
    {
        /// <summary>
        /// 添加一条库存回滚任务
        /// </summary>
        /// <param name="entity">库存回滚任务实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertTask(InventoryRollbackTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取需要退还库存的任务（一百条数据）
        /// </summary>
        /// <param name="executeCount">最大重试次数</param>
        /// <returns></returns>
        public async Task<List<InventoryRollbackTask>> GetListByRoll(int executeCount)
        {
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.ExcuteCount < executeCount);
            return await GetListAsync(filter: filter, limit: 100);
        }

        /// <summary>
        /// 修改此任务状态（任务执行成功或失败）
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateTask(InventoryRollbackTask entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.UpdateTime, entity.UpdateTime).Inc(x => x.ExcuteCount, 1).Set(x => x.Msg, entity.Msg).Set(x => x.State, entity.State);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}
