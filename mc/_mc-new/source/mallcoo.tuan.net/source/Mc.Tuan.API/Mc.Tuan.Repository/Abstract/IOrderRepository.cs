using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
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
    /// 订单仓储
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<Order> GetOrderAsync(string id);

        Order GetOrder(string id);
        /// <summary>
        /// 分页查询用户订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="lastCreateTimestamp"></param>
        /// <returns></returns>
        Task<List<Order>> GetUserOrdersAsync(long mallId, long userId, int count, long lastCreateTimestamp);
        /// <summary>
        /// 分页查询用户订单，按订单Id排序、分页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        Task<List<Order>> GetUserOrdersSortByIdAsync(long mallId, long userId, int count,string cutId, List<OrderStatus> orderstatus, int pageIndex, bool isWxMin);

        Task<List<OrderViewModel>> GetOrdersByQueryModel(OrderQueryModel model, int pageIndex, int limit);
        Task<List<OrderViewModel>> GetOrdersByQueryExportModel(OrderQueryModel model, int pageIndex, int limit);

        /// <summary>
        /// 通过条件查询用户订单信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        Task<List<Order>> GetUserOrders(long mallId, long userId, string cutId, List<TuanOffer> tuans,List<OrderStatus> orderstatus, int count);


        /// <summary>
        /// 获取拼单下的所有支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="orderIdList"></param>
        /// <returns></returns>
        List<Order> GetGroupOrder(long mallId, long tuanId, long groupId, List<string> orderIdList);

        /// <summary>
        /// 根据创建时间获取用户订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="tuans"></param>
        /// <param name="orderstatus"></param>
        /// <param name="beginCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <returns></returns>
        Task<List<Order>> GetUserOrdersByCreateTime(long mallId, long userId, List<long> tuanIds, List<OrderStatus> orderstatus, DateTime beginCreateTime, DateTime endCreateTime);
        /// <summary>
        /// 商场订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="startTime">支付开始时间</param>
        /// <param name="endTime">支付结束时间</param>
        /// <param name="pageingID">分页ID</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        Task<List<MallOrderListViewModel>> GetMallOrderListAsync(List<long> mallIdList, DateTime? startTime, DateTime? endTime, string pageingID,long tuanID,string orderId, string orderItemId, int pageSize = 20);
        /// <summary>
        /// 查询退单数据
        /// </summary>
        /// <param name="mallIdList"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageingID"></param>
        /// <param name="tuanID"></param>
        /// <param name="orderId"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<List<RefundOrder>> GetMallRefundOrderListAsync(List<long> mallIdList, DateTime? startTime, DateTime? endTime, string pageingID, long tuanID, string orderId, int pageSize = 20);
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="refundIdList"></param>
        /// <returns></returns>
        Task<List<MallOrderListViewModel>> GetMallOrderListByRefundIdAsync(List<string> refundIdList);
    }
}
