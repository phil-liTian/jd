using Mc.Mall.Entity;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.Activity
{
    /// <summary>
    /// 活动报名周期名额限制人次【每日、每周、每月】历史记录
    /// </summary>
    public class ActCyclePersionLimitHistoryStatisticsRepository : MallBase_OPLog_Repository_Mongo<ActCyclePersionLimitHistoryStatistics, string>
    {

    }
}
