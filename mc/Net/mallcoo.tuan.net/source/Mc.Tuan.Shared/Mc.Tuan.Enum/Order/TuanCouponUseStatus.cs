using System.ComponentModel;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购券状态
    /// </summary>
    public enum TuanCouponUseStatus
    {

        [Description("")]
        None = 0,

        /// <summary>
        /// 未使用
        /// </summary>
        [Description("未使用")]
        Normal = 1,
        /// <summary>
        /// 已使用
        /// </summary>
        [Description("已使用")]
        Used = 2,
        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 3,

        /// <summary>
        /// 已作废
        /// </summary>
        [Description("已作废")]
        GroupbuyCancel = 4,
        /// <summary>
        /// 废弃
        /// </summary>
        [Description("废弃")]
        Abandoned = 5
    }
}
