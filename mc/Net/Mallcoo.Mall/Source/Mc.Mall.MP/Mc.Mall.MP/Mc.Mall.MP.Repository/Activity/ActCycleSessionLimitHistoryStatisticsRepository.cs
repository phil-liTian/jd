using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 活动报名周期名额限制场次【每日、每周、每月】
    /// </summary>
    public class ActCycleSessionLimitHistoryStatisticsRepository : MallBase_OPLog_Repository_Mongo<ActCycleSessionLimitHistoryStatistics, string>
    {
    }
}
