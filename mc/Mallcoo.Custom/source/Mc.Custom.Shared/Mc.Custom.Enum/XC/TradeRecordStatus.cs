using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.XC
{
    public enum TradeRecordStatus
    {
        [Description("积分中")]
        Doing = 0,

        [Description("积分成功")]
        Success = 1,

        [Description("积分失败")]
        Fail = -1,

        [Description("积分超时")]
        Timeout = -2

    }
}
