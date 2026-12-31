using System.ComponentModel;

namespace Mc.Custom.Enum.HT
{
    public enum HTRechargeStatus
    {
        /// <summary>
        /// 充值成功
        /// </summary>
        [Description("充值成功")]
        Success = 1,

        /// <summary>
        /// 已支付待充值
        /// </summary>
        [Description("已支付待充值")]
        PaySuccess = 2,

        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        WaitPay = 3,

        /// <summary>
        /// 充值失败（已退款）
        /// </summary>
        [Description("充值失败（已退款）")]
        Refunded = 11,

        /// <summary>
        /// 充值失败
        /// </summary>
        [Description("充值失败")]
        Refunding = 12,

        /// <summary>
        /// 充值失败（退款失败）
        /// </summary>
        [Description("充值失败（退款失败）")]
        RefundFail = 13,

        /// <summary>
        /// 支付失败
        /// </summary>
        [Description("支付失败")]
        PayFail = -1,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancel = 0,
    }
}
