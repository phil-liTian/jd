using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账接收方激活状态
    /// </summary>
    public enum ReceiverActiveState : int
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 未激活
        /// </summary>
        [Description("未激活")]
        WaitActive = 1,
        /// <summary>
        /// 已激活
        /// </summary>
        [Description("已激活")]
        Actived = 2,
        /// <summary>
        /// 已删除
        /// </summary>
        [Description("已删除")]
        Deleted = -1,
    }
}
