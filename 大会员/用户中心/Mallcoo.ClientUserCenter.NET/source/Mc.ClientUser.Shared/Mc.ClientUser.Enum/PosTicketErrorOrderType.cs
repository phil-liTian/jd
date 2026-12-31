using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 支付方式
    /// </summary>
    public enum PosTicketErrorOrderType
    {
        /// <summary>
        /// 非必填（防止序列问题）默认
        /// </summary>
        [Description("请选择")]
        None = 0,
        /// <summary>
        /// 跳过
        /// </summary>
        [Description("跳过")]
        JumpOver=1
    }
}
