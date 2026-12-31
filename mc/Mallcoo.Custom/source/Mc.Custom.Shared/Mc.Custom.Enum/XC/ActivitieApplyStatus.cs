using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XC
{
    public enum ActivitieApplyStatus
    {

        [Description("下线")]
        OffLine = 1,

        [Description("上线")]
        OnLine =2
    }
}
