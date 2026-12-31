using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 券回滚任务表 - 异步仓储
    /// </summary>
    public class CouponRollbackTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<CouponRollbackTask, string>
    {
        /// <summary>
        /// 新增一条订单券回滚任务表
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task Add(CouponRollbackTask task)
        {
            await base.InsertAsync(task);
        }
    }
}
