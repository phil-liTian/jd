using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 发票种类编码
    /// </summary>
    public enum InvoiceTypeEnum
    {
        /// <summary>
        /// 增值税专用发票
        /// </summary>
        [Description("增值税专用发票")]
        VATSpecialInvoice = 004,
        /// <summary>
        /// 增值税普通发票
        /// </summary>
        [Description("增值税普通发票")]
        VATInvoice = 007,
        /// <summary>
        /// 增值税电子发票
        /// </summary>
        [Description("增值税电子发票")]
        VATElectronicInvoice = 026,
        /// <summary>
        /// 增值税卷式发票
        /// </summary>
        [Description("增值税卷式发票")]
        VATVolumeInvoice = 025,
        /// <summary>
        /// 增值税电子专用发票
        /// </summary>
        [Description("增值税电子专用发票")]
        VATElectronicSpecialInvoice = 028
    }
}
