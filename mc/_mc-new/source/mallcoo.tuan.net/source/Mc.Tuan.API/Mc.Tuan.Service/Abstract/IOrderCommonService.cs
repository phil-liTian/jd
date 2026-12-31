using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.TaskLib;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 订单通用服务
    /// </summary>
    public interface IOrderCommonService
    {
        Order GetOrder(string orderId);
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<Order> GetOrderAsync(string orderId);
        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        Task<OrderItem> GetOrderItemAsync(string orderItemId);

        Task<List<OrderItem>> GetOrderItemsByRefundOrderIdAsync(string orderId, string refundOrderId);

        /// <summary>
        /// 订单列表分页查询，按订单Id排序、分页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        Task<List<Order>> GetUserOrdersAsync(long mallId, long userId, int count, string cutId, string orderStatus, int pageIndex, bool isWxMin = false);
        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<List<OrderItem>> GetOrderItems(string orderId);
        /// <summary>
        /// 查询订单详情(同步)
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        List<OrderItem> GetOrderItemsByOrderId(string orderId);

        /// <summary>
        /// 获取团购全局配置（异步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<GlobalConfig> GetGlobalConfigAsync(long mallId);

        /// <summary>
        /// 获取团购全局配置（同步）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        GlobalConfig GetGlobalConfigSync(long mallId);

        /// <summary>
        /// 回滚券库存
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="stock"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        bool RollbackTuanStock(long tuanId, int stock, string orderId);
        /// <summary>
        /// 标记订单为过期
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<Order, int>> ExpireOrderAsync(string orderId, string reason);

        ///// <summary>
        ///// 查看券包详情
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="UserID"></param>
        ///// <param name="ooderItemID">订单详单ID</param>
        ///// <returns></returns>
        //Task<API.ContractModel.ResponseModel<List<ListModel>>> GetCouponList(long mallID, long UserID, string orderItemID);
        /// <summary>
        /// 设置订单的买家留言字段
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task SetBuyerMsg(OrderDto order);
        bool OnDeliveryCouponTask(TaskRunInfo message);

        /// <summary>
        /// 分页查询订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<OrderListModel, int>> OrderList(OrderListParam request);
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<bool, int>> CancelOrderAsync(CancelOrderRequest request);

        /// <summary>
        /// 查询团购明细信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>> QueryOrderDetail(OrderDetailParam request);

        /// <summary>
        /// 获取订单扩展表（异步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<Entity.Tuan.OrderExtend> GetOrderExtendAsync(string orderId);



        /// <summary>
        /// 获取订单扩展表（同步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Entity.Tuan.OrderExtend GetOrderExtendByOrderIdSync(string orderId);

        /// <summary>
        /// 变更解冻信息字段
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        void UpdateUnFreezeInfo(OrderExtend orderExtend);

        /// <summary>
        /// 异步获取订单商品详情
        /// </summary>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        Task<List<OrderGoodsInfo>> GetOrderGoodsInfosByOrderItemIdsAsync(List<string> orderItemIds);

        /// <summary>
        /// 获取订单商品详情
        /// </summary>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        List<OrderGoodsInfo> GetOrderGoodsInfosByOrderItemIds(List<string> orderItemIds);

        /// <summary>
        /// 根据订单号Id获取
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        List<BatchDeliveryCouponRecord> GetDeliveryCouponRecordsByOrderId(string orderId);


        /// <summary>
        /// 同步设置订单扩展表分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        void UpdateOrderExtendShareStatusSync(string orderId, TuanShareStatus status);

        Task<Raven.Rpc.IContractModel.ResponseModel<OrderListResponse, int>> GetOrderList(GetOrderListParam request);

    }
}
