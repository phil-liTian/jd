using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.InnerAuth
{
    public enum BindUserStatus
    {
        [Description("绑定")]
        Bind = 1,
        [Description("解绑")]
        UnBind = 2
    }
}
