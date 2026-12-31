using System.ComponentModel;

namespace Mc.Settlement.Enum
{
    /// <summary>
    /// 消息队列推送时间
    /// </summary>
    public enum PushStatus
    {
        /// <summary>
        /// 初始值
        /// </summary>
        [Description("初始值")]
        None = 0,

        /// <summary>
        /// 推送成功
        /// </summary>
        [Description("推送成功")]
        Success = 1,
        /// <summary>
        /// 推送失败
        /// </summary>
        [Description("推送失败")]
        Failed = 2,

    }
}
