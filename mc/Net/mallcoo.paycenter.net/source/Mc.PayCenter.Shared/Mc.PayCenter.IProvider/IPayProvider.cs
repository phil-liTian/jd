using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 支付下单退款相关provider
    /// </summary>
    public interface IPayProvider
    {
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task OrderQuery(OrderQueryTask task);

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="appId"></param>
        /// <param name="flowId"></param>
        /// <returns></returns>
        Task<PayParams> PayParams(PaymentOrder order, string openid = "", string returnUrl = "", string appId = "", string flowId = "");

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task RefundQuery(RefundOrder order);

        /// <summary>
        /// 支付回调处理
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<string> CallBack(string notify, int channel);

        /// <summary>
        /// 通用支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<PayCallbackResponse> CallBackCommon(string notify, int channel);

        /// <summary>
        /// 退款处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task<bool> DoOrderRefund(RefundOrder order);

        /// <summary>
        /// 退款回调
        /// 注意这边不是所有的渠道都会实现
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<RefundCallbackResponse> RefundCallBack(string notify, int channel);

        /// <summary>
        /// 订单支付通知
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<PayNotifyResponse> OrderPayNotify(AppNotifyTaskModel task);

    }
}
