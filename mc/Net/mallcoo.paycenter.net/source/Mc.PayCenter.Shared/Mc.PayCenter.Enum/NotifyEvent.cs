using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 通知事件类型
    /// </summary>
    public enum NotifyEvent:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 手动退款通知
        /// </summary>
        [Description("手动退款通知")]
        MaunalRefund =1,
    }
}
