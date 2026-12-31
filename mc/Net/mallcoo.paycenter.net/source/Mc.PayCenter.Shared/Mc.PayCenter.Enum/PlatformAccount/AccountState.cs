using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PlatformAccount
{
    public enum AccountState
    {
        [Description("空")]
        None =0,
        [Description("未启用")]
        WaitEnabled = 1,
        [Description("已启用")]
        Enabled = 2,
        [Description("已删除")]
        Deleted = -1,
    }
}
