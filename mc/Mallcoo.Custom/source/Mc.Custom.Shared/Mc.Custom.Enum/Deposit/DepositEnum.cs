using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Deposit
{
    public enum DepositPayType
    {
        /// <summary>
        /// 礼品卡
        /// </summary>
        [Description("礼品卡")]
        GiftCard = 1,

        /// <summary>
        /// 现金
        /// </summary>
        [Description("现金")]
        Cash = 2,

    }

    public enum DepositPayChannel
    {
        /// <summary>
        /// 微信支付
        /// </summary>
        [Description("微信支付")]
        WeiXinPay = 1,

        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        AliPay = 2,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 3,

    }
    public enum DepositPayResult
    {

    }

    public enum DepositPayStatus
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
        /// 充值失败（退款中）
        /// </summary>
        [Description("充值失败（退款中）")]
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

    /// <summary>
    /// 红包充值状态
    /// </summary>
    public enum DepositRedEnvelopePayStatus
    {
        /// <summary>
        /// 支付成功
        /// </summary>
        [Description("支付成功")]
        Success = 1,

        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        WaitPay = 3,

        /// <summary>
        /// 发红包成功
        /// </summary>
        [Description("发红包成功")]
        HandOutSuccess = 10,

        /// <summary>
        /// 红包（已退款）
        /// </summary>
        [Description("红包（已退款）")]
        Refunded = 11,

        /// <summary>
        /// 红包（退款中）
        /// </summary>
        [Description("红包（退款中）")]
        Refunding = 12,

        /// <summary>
        /// 红包（退款失败）
        /// </summary>
        [Description("红包（退款失败）")]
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
