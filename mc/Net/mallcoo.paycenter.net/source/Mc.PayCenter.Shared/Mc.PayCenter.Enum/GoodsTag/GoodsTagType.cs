using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// GoodsTag类型
    /// </summary>
    public enum GoodsTagType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall = 1,
        /// <summary>
        /// 用户
        /// </summary>
        [Description("用户")]
        User = 2,
    }
}
