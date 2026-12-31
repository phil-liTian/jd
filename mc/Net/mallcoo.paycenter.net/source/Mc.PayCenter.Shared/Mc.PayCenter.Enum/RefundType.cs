using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 退款类型
    /// </summary>
    public enum RefundType:int
    {
        /// <summary>
        /// 无意义数据
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 自动退款
        /// </summary>
        [Description("自动退款")]
        Auto =1,
        /// <summary>
        /// 申请退款
        /// </summary>
        [Description("手动退款")]
        Reply =2,
    }
}
