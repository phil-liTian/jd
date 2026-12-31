using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 
    /// </summary>
    public interface ICombineOrderService : IPaymentOrderService
    {
        //Task<bool> Exists(string orderNo, int appid);
        //Task<Combine> GetByOrderNoAndAppid(string orderNo, int appid);

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        Task<PayOrderResponse> CreatePayOrder(PayOrderRequest request, bool delay = false);

        /// <summary>
        /// 支付单状态查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<NewPayOrderStatus> OrderStateQuery(OrderQueryRequest request);

        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RefundResponse> RefundCreate(NewRefundRequest request);

        /// <summary>
        /// 支付回调处理
        /// </summary>
        /// <param name="notify">通知内容</param>
        /// <param name="channel">通知渠道</param>
        /// <returns></returns>
        Task<string> CallBack(string notify, int channel);
    }
}
