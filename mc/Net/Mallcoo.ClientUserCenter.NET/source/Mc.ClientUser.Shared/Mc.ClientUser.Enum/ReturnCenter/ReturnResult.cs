using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 退还结果(暂时退货中心使用)
    /// </summary>
    public enum ReturnResult
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Description("已退")]
        Success=1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("退还失败")]
        Fail =2,
    }
}
