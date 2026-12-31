using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购分账状态
    /// </summary>
    public enum TuanShareStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 待分账
        /// </summary>
        [Description("待分账")]
        Waiting = 1,
        /// <summary>
        /// 创建分账单失败
        /// </summary>
        [Description("创建分账单失败")]
        CreateFailed = 2,
        /// <summary>
        /// 分帐中
        /// </summary>
        [Description("分帐中")]
        Sharing = 3,
        /// <summary>
        ///部分分账
        /// </summary>
        [Description("部分分账")]
        PartialShared= 4,
        /// <summary>
        /// 已分账
        /// </summary>
        [Description("已分账")]
        Success = 5,
        /// <summary>
        /// 无需分账
        /// </summary>
        [Description("无需分账")]
        NotNeedShare = 6
    }
}
