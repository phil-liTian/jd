using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 直播状态
    /// </summary>
    [Description("直播状态")]
    public enum LiveStatus
    {
        [Description("直播中")]
        Live = 101,
        [Description("未开始")]
        NotStart = 102,
        [Description("已结束")]
        End = 103,
        [Description("禁播")]
        Forbid = 104,
        [Description("暂停")]
        Suspend = 105,
        [Description("异常")]
        Excption = 106,
        [Description("已过期")]
        Expired = 107

    }
}
