using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 优惠订单执行状态
    /// </summary>
    public enum PromotionExecuteStatus : int
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        Executing = 2,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success =3,

        /// <summary>
        /// 部分成功
        /// </summary>
        [Description("部分成功")]
        PartSuccess = 4,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure =5,
    }
}
