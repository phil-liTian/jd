using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 组件支付状态
    /// </summary>
    public enum ComponentPayStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 支付成功 
        /// </summary>
        [Description("支付成功")]
        SUCCESS = 1,
        /// <summary>
        /// 支付失败
        /// </summary>
        [Description("支付失败")]
        FAIL = 2,
    }
}
