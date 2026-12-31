using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 获取活动Or优惠券相关数据
    /// </summary>
    public class ActivityCouponTaskRepo: MallSPBaseRepository_Mongo<ActivityCouponTask, long>
    {
    }
}
