using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.OfflineConsume;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 线下消费服务
    /// </summary>
    public interface IOffLineConsumeService
    {
        /// <summary>
        /// 获取线下消费积分
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> GetOffLineConsumeBonus(OffLineConsumeBonusTask task);

        /// <summary>
        /// 获取线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<OrderListGetResponse> GetOrderList(OrderListGetRequest request);

        /// <summary>
        /// 根据交易单号获取线下消费退单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        Task<RefundOrderListGetResponse> GetRefundOrderList(RefundOrderListGetRequest request);

        /// <summary>
        /// 验证是否开启自动积分
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        Task<CheckOpenAutoBonusPointResponse> CheckAutoBonusPoint(CheckOpenAutoBonusPointRequest request);
        /// <summary>
        /// 导出线下消费订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> ExportOrderList(OrderListGetRequest request);
    }
}
