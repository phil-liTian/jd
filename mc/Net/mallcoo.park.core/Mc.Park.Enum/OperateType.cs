using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 操作类型
    /// </summary>
    public enum OperateType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NIL = 0,

        /// <summary>
        /// 增加额度
        /// </summary>
        [Description("增加额度")]
        Increase = 1,

        /// <summary>
        /// 减少额度
        /// </summary>
        [Description("减少额度")]
        Decrease = 2,
        /// <summary>
        /// 发放减免
        /// </summary>
        [Description("发放减免")]
        Grant = 3,

        /// <summary>
        /// 过期退回
        /// </summary>
        [Description("过期退回")]
        Overdue = 4,

        /// <summary>
        /// 缴费失败退回
        /// </summary>
        [Description("缴费失败退回")]
        FailBack = 5,
    }
}
