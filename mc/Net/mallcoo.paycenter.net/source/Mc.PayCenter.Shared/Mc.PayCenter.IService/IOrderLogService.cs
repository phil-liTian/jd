using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 订单日志业务接口
    /// </summary>
    public interface IOrderLogService
    {
        /// <summary>
        /// 批量添加到数据库
        /// </summary>
        /// <param name="logs"></param>
        /// <returns></returns>
        Task InsertMany(IEnumerable<OrderLog> logs);
        /// <summary>
        /// 添加支付单创建日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        Task<OrderLog> AddCreateLog(string orderNo, DateTime createTime);

        /// <summary>
        /// 支付日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="paymentTime"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<OrderLog> AddPaymentLog(string orderNo, DateTime paymentTime, int channel);

        /// <summary>
        /// 支付日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="paymentTime"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task AddPaymentLogs(List<Tuple<string, DateTime, int>> orderLogs);

        /// <summary>
        /// 退款创建日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="refundNo"></param>
        /// <param name="createTime"></param>
        /// <param name="channel"></param>
        /// <param name="remark"></param>
        /// <param name="refundType"></param>
        /// <returns></returns>
        Task<OrderLog> AddRefundCreateLog(string orderNo, string refundNo, DateTime createTime, int channel, string remark, RefundType refundType);


        /// <summary>
        /// 退款成功日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="refundNo"></param>
        /// <param name="channel"></param>
        /// <param name="refundTime"></param>
        /// <param name="refundType"></param>
        /// <returns></returns>
        Task<OrderLog> AddRefundSucessLog(string orderNo, string refundNo, int channel, DateTime refundTime, RefundType refundType);

        /// <summary>
        /// 转手动退款日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="refundNo"></param>
        /// <param name="orderTime"></param>
        /// <param name="channel"></param>
        /// <param name="refundType"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        Task<OrderLog> AddManualCreateLog(string orderNo, string refundNo, DateTime orderTime, int channel, RefundType refundType, string remark);

        /// <summary>
        /// 手动退款成功日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="refundNo"></param>
        /// <param name="channel"></param>
        /// <param name="refundTime"></param>
        /// <param name="refundType"></param>
        /// <param name="save"></param>
        /// <returns></returns>
        Task<OrderLog> AddManualSuccessLog(string orderNo, string refundNo, int channel, DateTime refundTime, RefundType refundType, bool save = true);

        /// <summary>
        /// 手动退款取消日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="refundNo"></param>
        /// <param name="channel"></param>
        /// <param name="refundTime"></param>
        /// <param name="remark"></param>
        /// <param name="refundType"></param>
        /// <param name="save"></param>
        /// <returns></returns>
        Task<OrderLog> AddManualCancelLog(string orderNo, string refundNo, int channel, DateTime refundTime, string remark, RefundType refundType, bool save = true);
        /// <summary>
        /// 获取订单日志
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task<List<OrderLog>> GetOrderLogsByNo(string orderNo);
        /// <summary>
        /// 获取退款单日志
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        Task<List<OrderLog>> GetRefundLogsByNo(string refundNo);
        /// <summary>
        /// 获取所有已记录日志的订单号
        /// </summary>
        /// <returns></returns>
        Task<List<string>> GetAllOrderNos();
        /// <summary>
        /// 添加退款处理日志
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task AddRefundProcessLog(RefundOrder order);
    }
}
