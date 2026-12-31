using System.ComponentModel;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 券核销类型
    /// </summary>
    public enum CouponVerificationType
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 商场核销
        /// </summary>
        [Description("商场核销")]
        MallVerification = 1,
        /// <summary>
        /// 商家核销
        /// </summary>
        [Description("商家核销")]
        ShopVerification = 2
    }
}
