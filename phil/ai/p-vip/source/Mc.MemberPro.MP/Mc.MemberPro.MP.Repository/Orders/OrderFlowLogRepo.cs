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
    /// 订单流水日志仓储
    /// </summary>
    public class OrderFlowLogRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderFlowLog, string>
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

        /// <summary>
        /// 获取指定退款单的流水日志集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="refundNo">退款单ID</param>
        /// <returns></returns>
        public async Task<List<OrderFlowLog>> GetListByRefund(long mallID, long orderID, string refundNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.OrderID == orderID && x.RefundNo == refundNo && x.FlowLogType == Enum.FlowLogType.OrderRefund);
            var sort = Sort.Ascending(x => x.OperateTime);

            return await GetListAsync(filter, sort: sort);
        }
    }
}
