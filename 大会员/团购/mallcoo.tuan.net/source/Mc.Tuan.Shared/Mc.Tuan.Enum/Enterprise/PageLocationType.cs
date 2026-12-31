using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 页面位置类型
    /// </summary>
    public enum PageLocationType
    {
        /// <summary>
        /// 龙
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 订单详情页
        /// </summary>
        [Description("订单详情页")]
        OrderDetail = 1,
        /// <summary>
        ///支付结果页
        /// </summary>
        [Description("支付结果页")]
        PayResult = 2,
    }
}
