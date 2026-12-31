using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 限制类型
    /// </summary>
    public enum LimitType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NULL = 0,

        /// <summary>
        /// 全生命周期
        /// </summary>
        [Description("全生命周期")]
        All = 1,

        /// <summary>
        /// 周期次数
        /// </summary>
        [Description("周期次数")]
        Frequency = 2,

        /// <summary>
        /// 日次数
        /// </summary>
        [Description("日次数")]
        Times = 3,
    }
}
