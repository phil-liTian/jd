using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 订单日志事件
    /// </summary>
    public enum OrderEvent
    {
         /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None=0,
         /// <summary>
        /// 订单创建
        /// </summary>
        [Description("订单创建")]
        Create=1,
         /// <summary>
        /// 订单支付
        /// </summary>
        [Description("订单支付")]
        Payment=2,
         /// <summary>
        /// 重复支付
        /// </summary>
        [Description("重复支付")]
        RepeatPay=3,
         /// <summary>
        /// 超时支付
        /// </summary>
        [Description("超时支付")]
        OutTimePay=4,
         /// <summary>
        /// 退款创建
        /// </summary>
        [Description("退款创建")]
        Refund=5,
        /// <summary>
        /// 退款受理（第三方）
        /// </summary>
        [Description("退款受理")]
        RefundProcess = 10,
        /// <summary>
        /// 退款成功
        /// </summary>
        [Description("退款成功")]
        RefundSuccess=6,
         /// <summary>
        /// 转入手动退款
        /// </summary>
        [Description("转入手动退款")]
        RefundManual=7,
         /// <summary>
        /// 手动退款完成
        /// </summary>
        [Description("手动退款完成")]
        ManualSuccess=8,
        /// <summary>
        /// 手动退款取消
        /// </summary>
        [Description("手动退款取消")]
        ManualCanceled = 9,
    }
}
