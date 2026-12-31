using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.HaiGuan
{
    /// <summary>
    /// 更新上报海关任务
    /// </summary>
    public class UpdateRepoetTaskRequest
    {
        /// <summary>
        /// 任务Id
        /// </summary>
        public string TaskId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行描述
        /// </summary>
        public string Msg { get; set; }
    }
}
