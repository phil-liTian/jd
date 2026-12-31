using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 满减类别
    /// </summary>
    [Description("满减类别")]
    public enum MoneyOffType : int
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 满额立减 | 1
        /// </summary>
        [Description("满额立减")]
        FullMoney = 1,

        /// <summary>
        /// 满件立减 | 2
        /// </summary>
        [Description("满件立减")]
        FullQuantity = 2,
    }
}
