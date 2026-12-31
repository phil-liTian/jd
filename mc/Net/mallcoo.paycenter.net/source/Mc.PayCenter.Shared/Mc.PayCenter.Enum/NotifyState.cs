using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付或退款通知应用系统状态
    /// </summary>
    public enum NotifyState
    {
        /// <summary>
        /// 等待通知
        /// </summary>
        Watting=1,
        /// <summary>
        /// 通知成功
        /// </summary>
        Success = 2,
        /// <summary>
        /// 超出重试次数
        /// </summary>
        OutOfRetryCount = 3,
        /// <summary>
        ///重复数据
        /// </summary>
        RepeatData=4,
        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Processing = 5
    }
}
