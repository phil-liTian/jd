using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 任务状态
    /// </summary>
    public enum ExecuteStatusEnum
    {
        /// <summary>
        /// 待执行
        /// </summary>
        WaitExecute=1,

        /// <summary>
        /// 执行中
        /// </summary>
        Executing = 3,

        /// <summary>
        /// 执行成功
        /// </summary>
        ExecuteSuccess=10,
        /// <summary>
        /// 执行失败
        /// </summary>
        ExecuteFail = 20
    }
}
