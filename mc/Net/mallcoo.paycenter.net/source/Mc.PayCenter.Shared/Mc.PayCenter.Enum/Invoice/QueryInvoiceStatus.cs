using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 开票查询状态
    /// </summary>
    public enum QueryInvoiceStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("全部")]
        None = 0,
        /// <summary>
        /// 可开票
        /// </summary>
        [Description("可开票")]
        CanInvoiced = 1,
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
        /// <summary>
        /// 未解锁
        /// </summary>
        [Description("未解锁")]
        LockInvoice = 4
    }
}
