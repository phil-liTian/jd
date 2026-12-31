using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 开票状态
    /// </summary>
    public enum InvoiceStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 未开票
        /// </summary>
        [Description("未开票")]
        NotInvoiced = 1 ,
        /// <summary>
        /// 开票中
        /// </summary>
        [Description("开票中")]
        Invoicing = 2,
        /// <summary>
        /// 已开票
        /// </summary>
        [Description("已开票")]
        Invoiced = 3,
    }
}
