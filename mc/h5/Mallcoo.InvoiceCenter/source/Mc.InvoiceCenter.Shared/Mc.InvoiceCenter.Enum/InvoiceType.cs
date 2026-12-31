using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 开票类型
    /// </summary>
    public enum InvoiceType
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("--")]
        UnKnow = 0,

        /// <summary>
        /// 企业
        /// </summary>
        [Description("企业")]
        Enterprise = 1,

        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        Personal = 2
    }

    /// <summary>
    /// 发票类型
    /// </summary>
    public enum InvoicingType {
        /// <summary>
        /// 电子普票
        /// </summary>
        [Description("电子普票")]
        VATEI = 1,

        /// <summary>
        /// 增值税电子专用发票
        /// </summary>
        [Description("增值税电子专用发票")]
        VATESI = 2,
    }

}
