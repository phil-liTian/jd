using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 重试分账类型
    /// </summary>
    public enum RetryShareType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 手动重试
        /// </summary>
        [Description("手动重试")]
        Manual = 1,
        /// <summary>
        /// 自动重试
        /// </summary>
        [Description("自动重试")]
        Auto = 2,
    }
}
