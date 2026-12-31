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
    /// 资格核心回滚任务表
    /// </summary>
    public class PromotionResetDiscountTaskRepo : MallSPBaseRepository_Mongo<PromotionResetDiscountTask, long>
    {
    }
}
