using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Data
{
    public interface IRefundOrderRepository : IDapperRepository<RefundOrder>
    {
        Task<long> CountAsync(SearchRefundOrderModel model);
        Task<IEnumerable<RefundOrder>> GetPage(SearchRefundOrderModel model, int pageSize, int pageIndex);
        Task<IEnumerable<RefundOrder>> GetPreRefundOrder(RefundState state);
        Task<IEnumerable<RefundOrder>> GetRefundOrderByState(RefundState state, int pageSize, string lastId);
        Task<IEnumerable<RefundOrder>> GetRefundOrderByOrderNo(string orderNo, long mallId);
        Task<IEnumerable<RefundOrder>> GetAutoRefundOrder(int channel, string orderNo);
        Task<IEnumerable<RefundOrder>> GetRefundOrderByIds(IEnumerable<string> oids);
        Task<IEnumerable<RefundOrder>> GetRefundOrderByOrderIds(IEnumerable<string> oids);
        Task<RefundOrder> GetByRefundNo(string refundNo, long mallId = 0, string payOrderId = "");

        /// <summary>
        /// 查询退款订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<IEnumerable<RefundOrder>> GetOrdersByAccountIdAndTime(long mallId, string beginTime, string endTime, string accountId);

    }
}
