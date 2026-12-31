using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 手动退款处理状态
    /// </summary>
    public enum ManualRefundState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        [Description("待处理")]
        Processing =1,
        /// <summary>
        /// 已处理完成（商场已确认退款）
        /// </summary>
        [Description("已处理完成")]
        Processed =2,
        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Canceled = 3,
        /// <summary>
        /// 重新退款
        /// </summary>
        [Description("已重新退款")]
        Retry = 4,
    }
}
