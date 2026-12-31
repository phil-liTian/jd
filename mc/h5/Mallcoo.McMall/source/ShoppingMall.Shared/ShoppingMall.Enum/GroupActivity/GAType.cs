using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 拼团类型
    /// </summary>
    public enum GAType
    {
        /// <summary>
        ///普通拼团
        /// </summary>
        [Description("普通拼团")]
        GeneralGroup = 1,
        /// <summary>
        /// 阶梯拼团
        /// </summary>
        [Description("阶梯拼团")]
        AdvancedGroup = 2,
    }
}
