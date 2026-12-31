using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 用户类型
    /// </summary>
    public enum UserLimitType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NULL = 0,

        /// <summary>
        /// 游客
        /// </summary>
        [Description("游客")]
        Tourist = 1,

        /// <summary>
        /// 用户
        /// </summary>
        [Description("用户")]
        User = 2,

        /// <summary>
        /// 会员
        /// </summary>
        [Description("会员")]
        Member = 3,

    }
}
