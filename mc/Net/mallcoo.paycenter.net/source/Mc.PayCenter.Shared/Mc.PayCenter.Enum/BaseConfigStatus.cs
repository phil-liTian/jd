using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 基础配置状态
    /// </summary>
    public enum BaseConfigStatus
    {
        /// <summary>
        /// 已下线
        /// </summary>
        [Description("已下线")]
        Disable = 0,
        /// <summary>
        /// 已上线
        /// </summary>
        [Description("已上线")]
        Normal = 1,
        /// <summary>
        /// 已删除
        /// </summary>
        [Description("已删除")]
        Delete = 2,
    }
}
