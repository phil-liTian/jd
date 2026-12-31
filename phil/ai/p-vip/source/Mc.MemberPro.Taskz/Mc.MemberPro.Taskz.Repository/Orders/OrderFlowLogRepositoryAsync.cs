using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 订单处理日志 - 异步仓储
    /// </summary>
    public class OrderFlowLogRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderFlowLog, string>
    {
        /// <summary>
        /// 新增数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(OrderFlowLog entity)
        {
            await InsertAsync(entity);
        }
    }
}
