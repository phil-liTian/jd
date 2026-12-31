using System.ComponentModel;

namespace Mc.Settlement.Enum
{
    /// <summary>
    /// 信用时长操作类型
    /// </summary>
    public enum CreditDurationOperationType
    {
        /// <summary>
        /// 
        /// </summary>
        None=0,
        /// <summary>
        /// 余额充足，信用时长为null
        /// </summary>
        [Description("余额充足")]
        BalanceEnough = 1,
        /// <summary>
        /// 欠费，进入信用时长
        /// </summary>
        [Description("欠费")]
        Arrears = 2,
    }
}
