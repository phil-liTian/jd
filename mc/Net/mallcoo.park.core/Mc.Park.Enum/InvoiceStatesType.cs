using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 开票类型
    /// </summary>
    public enum InvoiceStatesType
    {
        [Description("开票失败")]
        Fail = -3,

        [Description("开票超时")]
        Timeout = -2,

        [Description("预下单超时")]
        PreOrderTimeout = -1,

        [Description("申请中")]
        Applying = 0,

        [Description("预下单成功")]
        PreOrderSuccess = 1,

        [Description("开票中")]
        Opening = 2,

        [Description("开票成功")]
        Success = 3,

        [Description("申请失败")]
        ApplyFail = 1000,

    }
}
