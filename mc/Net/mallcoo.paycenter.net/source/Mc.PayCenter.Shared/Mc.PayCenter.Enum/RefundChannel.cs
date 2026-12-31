using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 手动退款渠道枚举
    /// </summary>
    public enum RefundChannel
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None =0,
        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        Ali=1,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeiXin =2,
        /// <summary>
        /// 现金
        /// </summary>
        [Description("现金")]
        Cash =3,
        /// <summary>
        /// 银行卡
        /// </summary>
        [Description("银行卡")]
        Bank =4,
    }
}
