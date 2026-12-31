using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Settlement.Enum
{
    public enum PreType
    {
        /// <summary>
        /// 占用
        /// </summary>
        [Description("占用")]
        Occupy = 1,
        /// <summary>
        /// 返还
        /// </summary>
        [Description("占用返还")]
        Return = 2,
        /// <summary>
        /// 使用
        /// </summary>
        [Description("使用")]
        Use = 3,
        /// <summary>
        /// 使用返还
        /// </summary>
        [Description("使用返还")]
        UseReturn = 4
    }
}
