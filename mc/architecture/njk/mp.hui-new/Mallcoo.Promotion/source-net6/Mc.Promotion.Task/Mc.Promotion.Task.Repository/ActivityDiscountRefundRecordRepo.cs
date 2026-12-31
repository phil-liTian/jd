using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 优惠核心回滚失败
    /// </summary>
    public class ActivityDiscountRefundRecordRepo : MallSPBaseRepository_Mongo<ActivityDiscountRefundRecord, long>
    {
    }
}
