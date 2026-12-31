using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Enum
{
    /// <summary>
    /// 菜单渠道
    /// </summary>
    public enum MenuChannel
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// H5
        /// </summary>
        [Description("H5")]
        H5 = 1,

        /// <summary>
        /// 小程序
        /// </summary>
        [Description("小程序")]
        MiniApp = 2
    }
}
