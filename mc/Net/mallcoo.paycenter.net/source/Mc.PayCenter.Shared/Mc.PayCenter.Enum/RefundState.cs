using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 退款状态
    /// </summary>
    public enum RefundState : int
    {

        /// <summary>
        /// 无意义数据
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 准备退款
        /// </summary>
        [Description("准备退款")]
        PreRefund = 1,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 2,
        /// <summary>
        /// 退款完成
        /// </summary>
        [Description("退款完成")]
        Refunded = 3,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 4,
        /// <summary>
        /// 转入手动处理
        /// </summary>
        [Description("转入手动处理")]
        Manual = 5,

    }
}
