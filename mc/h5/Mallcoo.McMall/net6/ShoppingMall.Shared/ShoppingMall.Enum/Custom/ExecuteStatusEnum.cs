using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        [Description("待执行")]
        WaitExecute=1,

        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        Executing = 3,

        /// <summary>
        /// 执行成功
        /// </summary>
        [Description("执行成功")]
        ExecuteSuccess =10,
        /// <summary>
        /// 执行失败
        /// </summary>
        [Description("执行失败")]
        ExecuteFail = 20
    }
}
