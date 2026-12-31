using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 退款单仓储
    /// </summary>
    public interface IRefundOrderRepository
    {
        /// <summary>
        /// 查询退款单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<RefundOrder> GetRefundOrderAsync(string id);

        RefundOrder GetRefundOrder(string id);
        /// <summary>
        /// 根据第三方退款单号查询退款单
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <returns></returns>
        Task<RefundOrder> GetRefundOrderByRefundNumberAsync(string refundNumber);

        Task<List<RefundOrderViewModel>> GetRefundOrdersByModel(RefundOrderQueryModel model, int pageIndex, int limit);

        /// <summary>
        /// 查询退款审核中团购退单数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
       Task<int> GetAudingCount(long mallID);
        /// <summary>
        /// 根据订单号获取退款单
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<RefundOrder>> GetRefundOrderByMallIdOrderId(string orderId, long mallId);

        /// <summary>
        /// 根据mallId和订单号ids获取退款单
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<RefundOrder>> GetRefundOrderByMallIdAndOrderIds(IEnumerable<string> orderIds, long mallId);
    }
}
