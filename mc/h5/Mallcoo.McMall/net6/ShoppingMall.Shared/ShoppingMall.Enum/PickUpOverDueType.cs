using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 过期完成类型
    /// </summary>
    public enum PickUpOverDueType
    {
        /// <summary>
        /// 用于卡券
        /// </summary>
        [Description("用于卡券")]
        None = 0,
        /// <summary>
        /// 自动退款
        /// </summary>
        [Description("自动退款")]
        Refund=1,
        /// <summary>
        /// 自动完成
        /// </summary>
        [Description("自动完成")]
        Complete =2
    }
}
