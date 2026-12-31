using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Enum
{
    /// <summary>
    /// 系统类型 1：页面，2：扫码，3：BI跳转
    /// </summary>
    public enum SystemType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 页面
        /// </summary>
        [Description("页面")]
        Page = 1,

        /// <summary>
        /// 扫码
        /// </summary>
        [Description("扫码")]
        ScanCode = 2,

        /// <summary>
        /// BI跳转
        /// </summary>
        [Description("BI跳转")]
        GotBI = 3,
        /// <summary>
        /// 小程序跳转
        /// </summary>
        [Description("小程序跳转")]
        GotMini = 4
    }
}
