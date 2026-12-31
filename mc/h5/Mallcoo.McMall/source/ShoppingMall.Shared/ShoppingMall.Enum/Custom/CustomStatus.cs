using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制明细状态
    /// </summary>
    public enum CustomStatus
    {
        /// <summary>
        /// 待定制
        /// </summary>
        [Description("待定制")]
        UnCustom = 1,

        /// <summary>
        /// 已定制
        /// </summary>
        [Description("已定制")]
        Customed = 2,
    }
}
