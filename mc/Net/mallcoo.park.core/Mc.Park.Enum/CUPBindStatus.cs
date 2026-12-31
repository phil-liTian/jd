using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 银联授权状态
    /// </summary>
    public enum CUPBindStatus
    {
        [Description("正常")]
        Normal = 0,

        [Description("已解绑")]
        Delete = 1,
    }
}
