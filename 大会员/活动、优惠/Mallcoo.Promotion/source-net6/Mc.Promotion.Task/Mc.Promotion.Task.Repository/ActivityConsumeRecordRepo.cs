using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动券监听记录
    /// </summary>
    public class ActivityConsumeRecordRepo : MallSPBaseRepository_Mongo<ActivityConsumeRecord, string>
    {
    }
}
