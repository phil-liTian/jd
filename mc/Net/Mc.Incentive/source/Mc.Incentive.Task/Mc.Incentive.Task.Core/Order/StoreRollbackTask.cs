using Mc.Incentive.Task.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 库存退回
    /// </summary>
    public class StoreRollbackTask
    {
        #region GetInstance
        private static readonly Lazy<StoreRollbackTask> _lazy = new Lazy<StoreRollbackTask>(() => { return new StoreRollbackTask(); });
        public static StoreRollbackTask GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        /// <summary>
        /// 重试次数
        /// </summary>
        private const int EXECUTECOUNT = 1;

        /// <summary>
        /// 退还库存
        /// </summary>
        public async System.Threading.Tasks.Task StoreRollback()
        {
            var storeRollTaskList = await InventoryRollbackTaskService.GetInstance.GetListByRoll(EXECUTECOUNT);
            if (storeRollTaskList == null || storeRollTaskList.Count == 0) { return; }

            var nowTime = DateTime.Now;

            foreach (var item in storeRollTaskList)
            {
                await IncentiveAdvancedRuleService.GetInstance.CountRollBack(item.IARID, item.StoreCount);
                item.UpdateTime = nowTime;
                item.State = Enum.StateType.Deleted;
                item.Msg = "成功";
                await InventoryRollbackTaskService.GetInstance.UpdateTask(item);
            }
        }
    }
}
