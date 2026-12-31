using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    /// <summary>
    /// 订单自动过期任务表
    /// </summary>
    public class OrderExpireTaskRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderExpireTask, string>
    {
    }
}
