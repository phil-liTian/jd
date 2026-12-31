using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Distribution
{
    /// <summary>
    /// 分销员与客户绑定状态
    /// </summary>
    public enum DisBindingStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 未绑定 | 1
        /// </summary>
        [Description("未绑定")]
        NotBinding = 1,

        /// <summary>
        /// 已绑定 | 2
        /// </summary>
        [Description("已绑定")]
        Binding = 2,

        /// <summary>
        /// 已解绑 | 3
        /// </summary>
        [Description("已解绑")]
        UnBinding = 3,
    }
}
