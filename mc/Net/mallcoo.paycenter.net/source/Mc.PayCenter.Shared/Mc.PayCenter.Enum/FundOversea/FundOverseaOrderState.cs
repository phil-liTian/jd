using System.ComponentModel;

namespace Mc.PayCenter.Enum.FundOversea
{
    /// <summary>
    /// 资金出境状态
    /// </summary>
    public enum FundOverseaOrderState
    {
        [Description("")]
        None = 0,

        /// <summary>
        /// 待申请出境
        /// </summary>
        [Description("待申请出境")]
        NotApply = 1,

        /// <summary>
        /// 已受理
        /// </summary>
        [Description("已申请，处理中")]
        Accept = 2,

        /// <summary>
        /// 出境成功
        /// </summary>
        [Description("出境成功")]
        Success = 3,

        /// <summary>
        /// 出境失败
        /// </summary>
        [Description("出境失败")]
        Fail = 4,

        /// <summary>
        /// 申请中
        /// </summary>
        [Description("申请中")]
        Apply = 5,



    }
}
