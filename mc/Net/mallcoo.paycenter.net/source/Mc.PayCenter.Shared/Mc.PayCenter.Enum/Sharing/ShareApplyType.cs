using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账退回申请类型
    /// </summary>
    public enum ShareReturnApplyType :int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 用户退款
        /// </summary>
        [Description("用户退款")]
        UserRefund = 1,
        /// <summary>
        /// 分账退回
        /// </summary>
        [Description("分账退回")]
        ShareReturn = 2,

    }
}
