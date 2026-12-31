using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider
{
    public interface IMcPayNewProcess : IMcPayProcess
    {
        /// <summary>
        /// 支付成功处理
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="notify">支付通知</param>
        /// <param name="needNotify">是否需要通知应用系统</param>
        /// <returns></returns>
        Task<bool> PayCompleted(CombinePaymentOrder order, PaymentNewNotify notify, bool needNotify = true);

        /// <summary>
        /// 支付单关闭处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> PayOrderClosed(CombinePaymentOrder order);

        /// <summary>
        /// 验证查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> ValidateQueryTask(OrderQueryTask task, CombinePaymentOrder order);

        /// <summary>
        /// 自动退款流程
        /// </summary>
        /// <param name="order"></param>
        /// <param name="accountVersion"></param>
        /// <param name="responseCode"></param>
        /// <param name="appid"></param>
        /// <param name="mchid"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        Task<RefundOrder> AutoRefundOrder(CombinePaymentOrder order, ResponseCode responseCode, string appid, string mchid, int accountVersion, PaymentNotify notify);
        /// <summary>
        /// 增加查询任务重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task IncreShareOrderQueryTaskCount(SharingOrderQueryTask task);
        /// <summary>
        /// 验证分账订单查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> ValidateShareOrderQueryTask(SharingOrderQueryTask task, SharingProfitOrder order);

    }
}
