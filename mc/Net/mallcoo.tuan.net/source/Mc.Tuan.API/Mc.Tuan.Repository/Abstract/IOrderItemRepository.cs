using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 订单详情仓储
    /// </summary>
    public interface IOrderItemRepository
    {
        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<OrderItem> GetOrderItemAsync(string id);
        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        OrderItem GetOrderItem(string id);
        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<List<OrderItem>> GetOrderItemsByOrderIdAsync(string orderId);

        List<OrderItem> GetOrderItemsByOrderId(string orderId);
        /// <summary>
        /// 根据退款单号查询
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        Task<List<OrderItem>> GetOrderItemsByRefundOrderIdAsync(string orderId, string refundOrderId);

        /// <summary>
        /// 根据退款单号查询
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        List<OrderItem> GetOrderItemsByRefundOrderId(string orderId, string refundOrderId);

        /// <summary>
        /// 根据Id和MallId查询订单详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<OrderItem> GetOrderItemByIdAndMallId(string id, long mallId);
        /// <summary>
        /// 根据订单号Ids获取订单子项列表
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        Task<List<OrderItem>> GetListByOrderIds(IEnumerable<string> oids);
        /// <summary>
        /// 查询可退款的数量
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        int GetOrderItemsCountByOrderId(string orderId);
    }
}
