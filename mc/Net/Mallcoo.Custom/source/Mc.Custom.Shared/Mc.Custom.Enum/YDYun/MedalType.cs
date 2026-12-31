using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.YDYun
{
    public enum MedalType
    {
        [Description("连续运动")]
        ContinueMotion=1,

        [Description("累计运动")]
        TotalMotion = 2,

        [Description("累积里程")]
        TotalDistance = 3,

        [Description("累积跑步次数")]
        RuningCount = 4,

        [Description("社区排名")]
        CommunityRanking = 5
    }
}
