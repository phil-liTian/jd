using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum
{
    /// <summary>
    /// 事件类型
    /// </summary>
    [Description("事件类型")]
    public enum EventType : int
    {
        /// <summary>
        /// 活动
        /// </summary>
        Activity=1,
        /// <summary>
        /// 优惠
        /// </summary>
        Promotion=2,
    }
}
