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
    /// 订单流程日志 - 异步仓储
    /// </summary>
    public class OrderFlowLogRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderFlowLog, string>
    {
        /// <summary>
        /// 添加一条订单流程日志到数据库中
        /// </summary>
        /// <param name="orderFlowLog"></param>
        /// <returns></returns>
        public async Task Add(OrderFlowLog orderFlowLog)
        {
            await base.InsertAsync(orderFlowLog);
        }
    }
}
