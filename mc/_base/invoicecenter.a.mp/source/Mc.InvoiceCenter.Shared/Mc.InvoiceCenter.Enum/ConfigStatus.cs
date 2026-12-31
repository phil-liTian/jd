using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 配置状态
    /// </summary>
    public enum ConfigStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 冻结
        /// </summary>
        [Description("冻结")]
        Freezed = 0,

        /// <summary>
        /// 注册审核中
        /// </summary>
        [Description("注册审核中")]
        Auditing = 2,
    }
}
