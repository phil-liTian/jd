using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 
    /// </summary>
    public enum MerchantEnterEnum
    {
        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        None = 0,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 2,
        /// <summary>
        /// 审核中
        /// </summary>
        [Description("审核中")]
        UnderReview = 3,

    }
}
