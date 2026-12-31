using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账收款账号类型
    /// </summary>
    public enum PaymentAccountType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 统一收款账号
        /// </summary>
        [Description("统一收款账号")]
        UnifiedPayment = 1,
        /// <summary>
        /// 全场手续费收款账号
        /// </summary>
        [Description("全场手续费收款账号")]
        ChargePayment = 2,
    }
}
