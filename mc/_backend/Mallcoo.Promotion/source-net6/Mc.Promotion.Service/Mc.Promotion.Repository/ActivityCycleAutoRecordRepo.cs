using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 循环周期操作记录
    /// </summary>
    public class ActivityCycleAutoRecordRepo : MallSPBaseRepository_Mongo<ActivityCycleAutoRecord, string>
    {
    }
}
