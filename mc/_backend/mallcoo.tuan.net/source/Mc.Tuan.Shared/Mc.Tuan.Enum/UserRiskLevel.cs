using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    public enum UserRiskLevel
    {
        /// <summary>
        /// 用户风险等级0
        /// </summary>
        None = 0,

        /// <summary>
        /// 用户风险等级1
        /// </summary>
        One = 1,

        /// <summary>
        /// 用户风险等级2
        /// </summary>
        Two = 2,

        /// <summary>
        /// 用户风险等级3
        /// </summary>
        Three = 3,

        /// <summary>
        /// 用户风险等级4
        /// </summary>
        [Description("用户风险等级4")]
        Four=4
    }
}
