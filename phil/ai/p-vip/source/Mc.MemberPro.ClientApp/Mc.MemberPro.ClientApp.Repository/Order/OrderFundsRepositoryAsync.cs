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
    /// 订单资金流水 - 异步仓储
    /// </summary>
    public class OrderFundsRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderFunds, string>
    {
        /// <summary>
        /// 添加一条订单资金流水数据
        /// </summary>
        /// <param name="orderFunds">订单资金流水实体</param>
        /// <returns></returns>
        public async Task Add(OrderFunds orderFunds)
        {
            await base.InsertAsync(orderFunds);
        }

        /// <summary>
        /// 批量添加订单资金流水数据
        /// </summary>
        /// <param name="orderFunds">订单资金流水实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(IEnumerable<OrderFunds> orderFunds)
        {
            await base.InsertBatchAsync(orderFunds);
        }
    }
}
