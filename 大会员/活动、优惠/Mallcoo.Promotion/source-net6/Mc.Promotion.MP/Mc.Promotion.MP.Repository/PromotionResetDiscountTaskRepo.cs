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
    /// 回滚优惠核心任务表
    /// </summary>
    public class PromotionResetDiscountTaskRepo : MallSPBaseRepository_Mongo<PromotionResetDiscountTask, long>
    {
    }
}
