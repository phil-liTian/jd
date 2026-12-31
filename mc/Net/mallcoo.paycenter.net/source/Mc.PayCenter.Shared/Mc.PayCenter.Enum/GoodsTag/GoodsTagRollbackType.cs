using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// GoodsTag回滚类型
    /// </summary>
    public enum GoodsTagRollbackType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("订单关闭")]
        OrderClosed = 1,
        /// <summary>
        /// 退款
        /// </summary>
        [Description("退款")]
         Refund = 2
    }
}
