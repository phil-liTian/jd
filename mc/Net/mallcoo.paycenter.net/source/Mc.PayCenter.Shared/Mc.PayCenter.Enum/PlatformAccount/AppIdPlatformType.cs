using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PlatformAccount
{
    public enum AppIdPlatformType
    {
        [Description("空")]
        None = 0,
        [Description("小程序")]
        MiniProgram = 1,
        [Description("公众号")]
        OfficialAccount = 2
    }
}
