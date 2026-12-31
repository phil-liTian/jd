using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// GoodsTag使用状态
    /// </summary>
    public enum UsedFavourStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 已扣除，猫酷端已扣除了优惠可使用次数，但渠道方尚未生效
        /// </summary>
        [Description("已扣除")]
        Reduced = 1,
        /// <summary>
        /// 未使用（未达到渠道方使用标准，最终没有使用优惠，优惠未使用）
        /// </summary>
        [Description("未使用")]
        NotUsed = 2,
        /// <summary>
        /// 已使用
        /// </summary>
        [Description("已使用")]
        Used = 3,
        /// <summary>
        /// 不满足使用条件
        /// </summary>
        [Description("不满足使用条件")]
        NotSatisfied = 4,

    }
}
