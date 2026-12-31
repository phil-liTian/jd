using System.ComponentModel;

namespace Mc.Tuan.Enum
{

    /// <summary>
    /// 冻结状态
    /// </summary>
    public  enum FundFreezeStatus
    {
        /// <summary>
        /// 默认
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 未解冻
        /// </summary>
        [Description("未解冻")]
        Wait = 1,
        /// <summary>
        /// 解冻中
        /// </summary>
        [Description("解冻中")]
        UnFreezing = 2,

        /// <summary>
        /// 已解冻
        /// </summary>
        [Description("已解冻")]
        UnFreezed = 3,
    }
}
