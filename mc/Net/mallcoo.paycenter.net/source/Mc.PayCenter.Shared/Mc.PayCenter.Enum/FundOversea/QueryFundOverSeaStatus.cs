using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 查询资金出境状态
    /// </summary>
    public enum QueryFundOverSeaStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("全部状态")]
        None = 0,
        /// <summary>
        /// 可申请出境
        /// </summary>
        [Description("待申请出境")]
        CanApply = 1,
        /// <summary>
        /// 已申请，处理中
        /// </summary>
        [Description("已申请，处理中")]
        Accept = 2,
        /// <summary>
        /// 出境成功
        /// </summary>
        [Description("出境成功")]
        Success = 3,

        /// <summary>
        /// 出境失败
        /// </summary>
        [Description("出境失败")]
        Fail = 4,
        /// <summary>
        /// 未解锁
        /// </summary>
        [Description("未解锁")]
        Locked = 5,
        /// <summary>
        /// 未超过退款期限
        /// </summary>
        [Description("未超过退款期限")]
        NotOverRefundPeriod = 6,
        /// <summary>
        /// 出境信息待补全
        /// </summary>
        [Description("出境信息待补全")]
        OrderInfoTobeCompleted = 7,
    }
}
