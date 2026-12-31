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
    /// 订单自动过期任务表 - 异步仓储
    /// </summary>
    public class OrderExpireTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderExpireTask, string>
    {
        /// <summary>
        /// 新增一条订单自动过期任务表
        /// </summary>
        /// <param name="orderExpireTask"></param>
        /// <returns></returns>
        public async Task Add(OrderExpireTask orderExpireTask)
        {
            await base.InsertAsync(orderExpireTask);
        }
    }
}
