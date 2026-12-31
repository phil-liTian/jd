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
    /// 更新券适用任务记录
    /// </summary>
    public class ActivityCouponTaskRecordRepo : MallSPBaseRepository_Mongo<ActivityCouponTaskRecord, string>
    {
    }
}
