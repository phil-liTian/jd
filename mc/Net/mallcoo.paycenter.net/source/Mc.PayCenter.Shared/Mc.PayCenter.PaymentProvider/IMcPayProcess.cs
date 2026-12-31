using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.SDK.McNotify;
namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 猫酷支付处理逻辑接口
    /// </summary>
    public interface IMcPayProcess
    {
        /// <summary>
        /// 支付成功处理
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="notify">支付通知</param>
        /// <param name="needNotify">是否需要通知应用系统</param>
        /// <returns></returns>
        Task<bool> PayCompleted(PaymentOrder order, PaymentNotify notify, bool needNotify = true);
        /// <summary>
        /// 退款完成
        /// </summary>
        /// <param name="order">退款单</param>
        /// <param name="notify">退款通知</param>
        /// <returns></returns>
        Task<bool> RefundCompleted(RefundOrder order, RefundNotify notify);
        /// <summary>
        /// 支付单关闭处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> PayOrderClosed(PaymentOrder order);

        /// <summary>
        /// 退款失败处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        Task<bool> RefundFailed(RefundOrder order,string code,string msg);
        /// <summary>
        /// 退款失败处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        Task<bool> RefundFailed(RefundOrder order, ResponseCode code);
        ///// <summary>
        ///// 生成退款单 
        ///// </summary>
        ///// <param name="order"></param>
        ///// <param name="request"></param>
        ///// <param name="channel"></param>
        ///// <param name="refundType"></param>
        ///// <param name="appid"></param>
        ///// <param name="mchid"></param>
        ///// <returns></returns>
        //RefundOrder GeneratRefundOrder(PaymentOrder order, RefundRequest request, int channel,
        //    RefundType refundType, string appid, string mchid);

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
        Task<RefundOrder> AutoRefundOrder(PaymentOrder order, ResponseCode responseCode, string appid, string mchid, int accountVersion, PaymentNotify notify);
        /// <summary>
        /// 支付完成通知应用系统
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<PayNotifyResponse> PayNotifyApp(AppNotifyTaskModel task);
        /// <summary>
        /// 退款完成通知应用系统
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> RefundNotifyApp(AppRefundNotifyTaskModel task);
        ///// <summary>
        ///// 保存交易流水
        ///// </summary>
        ///// <param name="order"></param>
        ///// <param name="notify"></param>
        ///// <returns></returns>
        //Task<bool> SaveTradeFlow(PaymentOrder order, PaymentNotify notify);
        /// <summary>
        /// 用户退款提醒
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> UserRefundMessage(UserRefundMessageTaskModel task);
        /// <summary>
        /// 用户退款提醒
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> UserPayMessage(UserPayMessageTaskModel task);
        /// <summary>
        /// 验证查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> ValidateQueryTask(OrderQueryTask task, PaymentOrder order);
        /// <summary>
        /// 增加查询任务重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task IncreQueryTaskCount(OrderQueryTask task);
        /// <summary>
        /// 创建退款任务
        /// </summary>
        /// <param name="refundNo">退款单号</param>
        /// <returns></returns>
        Task CreateRefundTask(string refundNo);
        /// <summary>
        /// 创建退款查询任务
        /// </summary>
        /// <param name="refundNo">退款单号</param>
        /// <returns></returns>
        Task CreateRefundQueryTask(string refundNo);

        /// <summary>
        /// 创建分账退回拆分任务
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        Task CreateSharingReturnSplitTask(string refundNo);

    }
}
