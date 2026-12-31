using Mc.Incentive.Entity.Other;
using Mc.Incentive.Task.Repository.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 库存退还
    /// </summary>
    public class InventoryRollbackTaskService
    {
        #region 仓储
        public InventoryRollbackTaskRepositoryAsync irtRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<InventoryRollbackTaskRepositoryAsync>();
            }
        }
        #endregion

        #region Init

        private static readonly Lazy<InventoryRollbackTaskService> _lazy = new Lazy<InventoryRollbackTaskService>(() => { return new InventoryRollbackTaskService(); });
        public static InventoryRollbackTaskService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private InventoryRollbackTaskService() { }

        #endregion

        /// <summary>
        /// 添加一条库存回滚任务
        /// </summary>
        /// <param name="entity">库存回滚任务实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertTask(InventoryRollbackTask entity)
        {
            await irtRep.InsertTask(entity);
        }

        /// <summary>
        /// 获取需要退还库存的任务（一百条数据）
        /// </summary>
        /// <param name="executeCount">最大重试次数</param>
        /// <returns></returns>
        public async Task<List<InventoryRollbackTask>> GetListByRoll(int executeCount)
        {
            return await irtRep.GetListByRoll(executeCount);
        }

        /// <summary>
        /// 修改此任务状态（任务执行成功或失败）
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateTask(InventoryRollbackTask entity)
        {
            await irtRep.UpdateTask(entity);
        }
    }
}
