using System.ComponentModel;

namespace Mc.Settlement.Enum
{
    /// <summary>
    /// 抵扣来源模式
    /// </summary>
    public enum DeductSourceType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 业务自定义
        /// </summary>
        [Description("业务自定义")]
        Custom = 1,
        /// <summary>
        /// 销控配置
        /// </summary>
        [Description("销控配置")]
        PmsConfig = 2,
        /// <summary>
        /// 销控后计费
        /// </summary>
        [Description("销控后计费")]
        PmsPostBill = 3,
    }
}
