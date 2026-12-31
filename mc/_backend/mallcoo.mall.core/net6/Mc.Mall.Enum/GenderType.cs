using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Enum


{
    /// <summary>
    /// 性别
    /// </summary>
    public enum GenderType
    {
        /// <summary>
        /// 不明的|0
        /// </summary>
        [Description(" 不明的")]
        Unknown = 0,

        /// <summary>
        /// 男性|1
        /// </summary>
        [Description(" 男性")]
        Male = 1,

        /// <summary>
        /// 女性|2
        /// </summary>
        [Description(" 女性")]
        Female = 2
    }
}
