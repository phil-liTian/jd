using System.ComponentModel;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制单明细状态
    /// </summary>
    public enum COrderDetailStatus
    {
        /// <summary>
        /// 待定制
        /// </summary>
        [Description("待定制")]
        UnCustom=1,

        /// <summary>
        /// 定制中
        /// </summary>
        [Description("定制中")]
        Customing=2,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding =3,

        /// <summary>
        /// 退款完成
        /// </summary>
        [Description("退款完成")]
        Refunded = 4,

        /// <summary>
        /// 售后中
        /// </summary>
        [Description("售后中")]
        SaleAftering = 5,

        /// <summary>
        /// 售后完成
        /// </summary>
        [Description("售后完成")]
        SaleAftered = 6,

        /// <summary>
        /// 定制完成
        /// </summary>
        [Description("定制完成")]
        Customed=10,


    }
}
