using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 
    /// </summary>
    public enum ShopBonusRuleType : int
    {
        /// <summary>
        /// I-发票不可积分
        /// </summary>
        [Description("I-发票不可积分")]
        NotInvoiceBonus = 1,
        /// <summary>
        /// II-需发票积分
        /// </summary>
        [Description("II-需发票积分")]
        InvoiceBonus = 2,
        /// <summary>
        /// III-发票不可自动积分
        /// </summary>
        [Description("III-发票不可自动积分")]
        NotInvoiceAutoBonus = 3,
        /// <summary>
        /// IV-复杂规则
        /// </summary>
        [Description("IV-复杂规则")]
        ComplexRule = 4
    }
}
