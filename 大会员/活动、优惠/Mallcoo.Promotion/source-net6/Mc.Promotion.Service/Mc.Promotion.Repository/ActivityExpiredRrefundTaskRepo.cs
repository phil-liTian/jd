using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 过期自动退任务
    /// </summary>
    public class ActivityExpiredRrefundTaskRepo : MallSPBaseRepository_Mongo<ActivityExpiredRrefundTask, long>
    {
    }
}
