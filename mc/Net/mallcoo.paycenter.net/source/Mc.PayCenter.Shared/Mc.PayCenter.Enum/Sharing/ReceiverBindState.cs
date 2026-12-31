using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账接收方绑定状态
    /// </summary>
    public enum ReceiverBindState : int
    {
        [Description("空")]
        None = 0,
        [Description("未绑定")]
        WaitBinded = 1,
        [Description("已绑定")]
        Binded = 2,
        [Description("已删除")]
        Deleted = -1,
    }
}
