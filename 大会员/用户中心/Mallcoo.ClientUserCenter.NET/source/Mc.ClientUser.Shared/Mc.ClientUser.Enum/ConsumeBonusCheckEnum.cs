using System;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 消费积分核查状态
    /// </summary>
    public enum ConsumeBonusCheckStatus
    {
        /// <summary>
        /// 待核查
        /// </summary>
        [Description("待核查")]
        WaitCheck = 1,
        /// <summary>
        /// 核查通过
        /// </summary>
        [Description("核查通过")]
        Passed = 2,
        /// <summary>
        /// 核查不通过
        /// </summary>
        [Description("核查不通过")]
        UnPassed = 3,
        /// <summary>
        /// 无需核查
        /// </summary>
        [Description("无需核查")]
        NoNeed = 4,
        /// <summary>
        /// 数据补全中（消费事件已到、ConsBonusHistory 尚未对上，禁止核查操作）
        /// </summary>
        [Description("数据补全中")]
        Filling = 5
    }

    /// <summary>
    /// 消费积分核查处理方式
    /// </summary>
    public enum CheckHandleType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,
        /// <summary>
        /// 退货
        /// </summary>
        [Description("退货")]
        Return = 1,
        /// <summary>
        /// 作废
        /// </summary>
        [Description("作废")]
        Discard = 2
    }
}
