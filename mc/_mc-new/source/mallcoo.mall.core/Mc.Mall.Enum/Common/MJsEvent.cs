using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 移动端Js事件
    /// </summary>
    public enum MJsEvent
    {
        #region 微信事件0-99
        /// <summary>
        /// 微信扫一扫
        /// </summary>
        WXScan = 1,

        #endregion

        #region 手机自身功能100-199
        /// <summary>
        /// 扫码积分
        /// </summary>
        ScanIntegral = 101,
        /// <summary>
        /// 拍照积分
        /// </summary>
        PhotoIntegral = 102,
        #endregion

    }
}
