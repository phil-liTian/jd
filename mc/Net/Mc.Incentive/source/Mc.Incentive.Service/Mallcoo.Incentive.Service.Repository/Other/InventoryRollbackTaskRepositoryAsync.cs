using System.Threading.Tasks;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.Service.Repository.Other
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
        public async Task InsertTask(InventoryRollbackTask entity)
        {
            await InsertAsync(entity);
        }
    }
}