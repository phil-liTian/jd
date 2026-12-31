using System.ComponentModel;

namespace Mc.PayCenter.Enum.FundOversea
{
    /// <summary>
    /// 临时资金处境单状态
    /// </summary>
    public enum TempFundOverseaOrderState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 未被使用
        /// </summary>
        [Description("未被使用状态")]
        NotUse = 1,

        /// <summary>
        /// 已被使用
        /// </summary>
        [Description("已被使用")]
        Used = 2,

        /// <summary>
        /// 过期
        /// </summary>
        [Description("过期")]
        Expired = 3
    }
}
