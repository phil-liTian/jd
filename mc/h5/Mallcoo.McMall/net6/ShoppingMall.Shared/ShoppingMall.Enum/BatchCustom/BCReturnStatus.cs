using System.ComponentModel;

namespace ShoppingMall.Enum.BatchCustom
{
    /// <summary>
    /// 批量下单退单状态
    /// </summary>
    public enum BCReturnStatus
    {
        /// <summary>
        /// 申请中
        /// </summary>
        [Description("申请退款中")]
        Apply = 1,

        /// <summary>
        /// 退款驳回
        /// </summary>
        [Description("退款驳回")]
        Reject = 20,

        /// <summary>
        /// 审核通过
        /// </summary>
        [Description("审核通过")]
        Approved = 30,

        /// <summary>
        /// 打款中
        /// </summary>
        [Description("打款中")]
        WaitReturn = 40,

        /// <summary>
        /// 退款完成
        /// </summary>
        [Description("退款完成")]
        Returned = 50,

        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        ReturnFail = 60,

        /// <summary>
        /// 退款取消
        /// </summary>
        [Description("退款取消")]
        Cancel =99,
    }
}
