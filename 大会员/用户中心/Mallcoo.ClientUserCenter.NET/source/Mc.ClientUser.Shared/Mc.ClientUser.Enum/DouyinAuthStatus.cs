using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 抖音平台授权状态
    /// </summary>
    public enum DouyinAuthStatus
    {
        /// <summary>
        /// 已授权
        /// </summary>
        [Description("已授权")]
        Authorized = 1,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancelled = 2,
    }
}
