using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    public enum TuanWithdrawStatus
    {

        [Description("")]
        None = 0,
        /// <summary>
        /// 不可提现
        /// </summary>
        [Description("不可提现")]
        CannotWithdraw = 1,
        /// <summary>
        /// 可提现
        /// </summary>
        [Description("可提现")]
        Withdrawable = 2,


    }
}
