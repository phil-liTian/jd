using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 发票类型
    /// </summary>
    public enum InvoiceType
    {
        [Description("无")]
        NoSelect = 0,

        [Description("电子发票")]
        Electronic = 1,

        [Description("服务台开票")]
        ServiceDesk = 2,
    }
}
