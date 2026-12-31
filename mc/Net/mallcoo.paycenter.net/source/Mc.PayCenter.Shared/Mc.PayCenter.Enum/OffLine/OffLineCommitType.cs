using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 线下积分提交类型
    /// </summary>
    public enum OffLineCommitType : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 口碑
        /// </summary>
        [Description("自动提交")]
        Auto = 1,
        /// <summary>
        /// 口碑
        /// </summary>
        [Description("手动提交")]
        manual = 2,
    }
}
