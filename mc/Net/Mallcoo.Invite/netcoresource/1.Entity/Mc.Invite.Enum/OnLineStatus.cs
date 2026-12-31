using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Enum
{
    /// <summary>
    /// 在线状态
    /// </summary>
    public enum OnLineStatus
    {
        /// <summary>
        /// 已上线
        /// </summary>
        [Description("已上线")]
        OnLine = 1,

        /// <summary>
        /// 已下线
        /// </summary>
        [Description("已下线")]
        OffLine = 0,
    }
}
