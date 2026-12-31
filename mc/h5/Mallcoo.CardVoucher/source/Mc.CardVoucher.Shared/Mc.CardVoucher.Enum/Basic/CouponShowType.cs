using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券展示类型
    /// </summary>
    [Description("券展示类型")]
    public enum CouponShowType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 二维码|1
        /// </summary>
        [Description("二维码")]
        QRCode = 1,

        /// <summary>
        /// 条形码|2
        /// </summary>
        [Description("条形码")]
        BarCode = 2,

        /// <summary>
        /// 第三方条形码|3
        /// </summary>
        [Description("第三方条形码")]
        ThirdPartyBarCode = 3,

        /// <summary>
        /// 第三方二维码|4
        /// </summary>
        [Description("第三方二维码")]
        ThirdPartyQRCode = 4,

        /// <summary>
        /// 不展示券码 | 6
        /// </summary>
        [Description("不展示券码")]
        DoNotShowCode = 6,
    }
}
