using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository.DouDian
{
    /// <summary>
    /// 抖音消息池任务表 仓储
    /// </summary>
    public class DouDianMsgPoolTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianMsgPoolTask, string>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="taskList"></param>
        public void AddBatch(List<DouDianMsgPoolTask> taskList)
        {
            InsertBatch(taskList);
        }
    }
}
