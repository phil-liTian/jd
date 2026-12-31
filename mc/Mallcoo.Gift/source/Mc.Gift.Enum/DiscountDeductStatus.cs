using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 扣减优惠核心（优惠价格）
    /// </summary>
    public enum DiscountDeductStatus
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("--")]
        Un = 0,
        /// <summary>
        /// 未扣除
        /// </summary>
        [Description("未扣除")]
        UnDeduct = 1,
        /// <summary>
        /// 已扣除
        /// </summary>
        [Description("扣除成功")]
        Deducted = 2,
        /// <summary>
        /// 已归还
        /// </summary>
        [Description("归还成功")]
        Return = 3,
        /// <summary>
        /// 扣除失败
        /// </summary>
        [Description("扣除失败")]
        DeductFail = -4,
        /// <summary>
        /// 扣除超时
        /// </summary>
        [Description("扣除超时")]
        DeductTimeout = -3,
        /// <summary>
        /// 归还失败
        /// </summary>
        [Description("归还失败")]
        ReturnFail = -2,
        /// <summary>
        /// 归还超时
        /// </summary>
        [Description("归还超时")]
        ReturnTimeout = -1,
    }
}
