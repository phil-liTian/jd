using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PlatformAccount
{
    public enum PlatformSubjectType
    {
        [Description("空")]
        None =0,
        [Description("南京艾逛")]
        NanJingAiGuang = 1,
        [Description("南京猫酷")]
        NanJingMallCoo = 2
    }
}
