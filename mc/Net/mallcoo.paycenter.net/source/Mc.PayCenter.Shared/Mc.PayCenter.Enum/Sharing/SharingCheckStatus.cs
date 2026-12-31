using System.ComponentModel;

namespace Mc.PayCenter.Enum.Sharing
{
    /// <summary>
    /// 分账检查状态
    /// </summary>
    public enum SharingCheckStatus : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 分账计算中
        /// </summary>
        [Description("分账计算中")]
        Wait = 1,

        /// <summary>
        /// 分账计算成功
        /// </summary>
        [Description("分账计算成功")]
        Finished = 2,

        /// <summary>
        /// 分账计算失败
        /// </summary>
        [Description("分账计算失败")]
        Failed = 3
    }
}
