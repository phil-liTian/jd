using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 过期自动退任务
    /// </summary>
    public class ActivityExpiredRrefundTaskRepo : MallSPBaseRepository_Mongo<ActivityExpiredRrefundTask, long>
    {
    }
}
