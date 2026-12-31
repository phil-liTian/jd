using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 周期性限购类型
    /// </summary>
    public enum BuyLimitType
    {
        [Description("空")]
        None = 0,
        /// <summary>
        /// 每日限购
        /// </summary>
        [Description("每日")]
        Day = 1,
        /// <summary>
        /// 每周限购
        /// </summary>
        [Description("每周")]
        Week = 2,
        /// <summary>
        ///每月限购
        /// </summary>
        [Description("每月")]
        Month = 3,
        /// <summary>
        /// 总限购
        /// </summary>
        [Description("总限购")]
        General = 4,
        /// <summary>
        /// 单次限购
        /// </summary>
        [Description("单次限购")]
        SingleBuyLimit = 5
    }
}
