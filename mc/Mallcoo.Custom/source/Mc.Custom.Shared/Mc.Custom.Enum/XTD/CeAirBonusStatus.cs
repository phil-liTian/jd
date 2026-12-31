using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum
{
    public enum CeAirBonusStatus
    {
        [Description("积分已扣减")]
        BonusReduced = 1,

        [Description("积分同步中")]
        BonusSynching = 2,

        [Description("积分同步成功")]
        BonusSyncSuccess = 3,

        [Description("积分同步失败")]
        BonusSyncFail = -3,

        [Description("积分同步超时")]
        BonusSyncTimeout = 4,
    }
}
