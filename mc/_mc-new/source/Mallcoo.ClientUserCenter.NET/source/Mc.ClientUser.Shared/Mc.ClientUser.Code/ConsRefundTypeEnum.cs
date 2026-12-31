using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Code
{
    public enum ConsRefundTypeEnum
    {
        /// <summary>
        /// 未退单
        /// </summary>
        [Description("未退单")]
        UnRefund = 1,
        /// <summary>
        /// 退单中
        /// </summary>
        [Description("退单中")]
        Refunding = 2,
        /// <summary>
        /// 退单完成
        /// </summary>
        [Description("退单完成")]
        Refunded = 3,
    }
}
