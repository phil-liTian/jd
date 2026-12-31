using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    public enum PlaceOrderStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 下单成功 
        /// </summary>
        [Description("下单成功")]
        SUCCESS = 1,
        /// <summary>
        /// 支付失败
        /// </summary>
        [Description("下单失败")]
        FAIL = 2,
    }
}
