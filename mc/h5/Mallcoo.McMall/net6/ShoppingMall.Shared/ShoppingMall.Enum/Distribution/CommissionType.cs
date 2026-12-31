using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 佣金计算方式
    /// </summary>
    public enum CommissionType
    {
        /// <summary>
        /// 未选择
        /// </summary>
        None=0,
        /// <summary>
        ///按比例
        /// </summary>
        [Description("按比例")]
        ByRate = 1,
        /// <summary>
        /// 按金额
        /// </summary>
        [Description("按金额")]
        ByAmount = 2,
    }
}
