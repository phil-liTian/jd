using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购分账类型
    /// </summary>
    public enum TuanShareType
    {
        [Description("")]
        None = 0,
        //
        // 摘要:
        //     商户收款
        [Description("商户收款")]
        ShopPayment = 1,

        /// <summary>
        /// 抽佣
        /// </summary>
        [Description("抽佣")]
        Commission = 2,
        /// <summary>
        /// 商户收款
        /// </summary>
        [Description("商场收款")]
        MallPayment = 3
    }
}
