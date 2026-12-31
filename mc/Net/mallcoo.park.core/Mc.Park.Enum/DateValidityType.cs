using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 有效期类型
    /// </summary>
    public enum DateValidityType
    {
        /// <summary>
        /// 长期
        /// </summary>
        [Description("长期")]
        Long = 1,
        /// <summary>
        /// 定期
        /// </summary>
        [Description("定期")]
        Fixed = 2,
        /// <summary>
        /// 周期
        /// </summary>
        [Description("周期")]
        Regular = 3,
    }
}
