using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 有效期类型
    /// </summary>
    public enum PeriodType
    {
        /// <summary>
        /// 限定有效期
        /// </summary>
        [Description("限定有效期")]
        LimitedValidity = 1,

        /// <summary>
        /// 长期有效
        /// </summary>
        [Description("长期有效")]
        LongTerm = 2,
    }
}
