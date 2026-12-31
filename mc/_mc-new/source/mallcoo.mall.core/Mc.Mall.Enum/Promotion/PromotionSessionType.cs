using System.ComponentModel;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 活动场次类型
    /// </summary>
    public enum PromotionSessionType:int
    {
        /// <summary>
        /// 单场次
        /// </summary>
        [Description("单场次")]
        Single = 1,
        /// <summary>
        /// 多场次
        /// </summary>
        [Description("多场次")]
        Multi = 2,
        /// <summary>
        /// 周期场次
        /// </summary>
        [Description("周期场次")]
        Cycle = 3
    }
}
