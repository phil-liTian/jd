using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 活动方主办类型
    /// </summary>
    [Description("活动方主办类型")]
    public enum TastingActOrganizerType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 平台 | 1
        /// </summary>
        [Description("平台")]
        Platform = 1,

        /// <summary>
        /// 经销商 | 2
        /// </summary>
        [Description("经销商")]
        Agency = 2,
    }
}
