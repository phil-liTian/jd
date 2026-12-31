using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 发券方式
    /// </summary>
    public enum CatSendCouponType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 指定用户发券
        /// </summary>
        [Description("指定用户发券")]
        AppointUser = 1,

        /// <summary>
        /// 扫码发券
        /// </summary>
        [Description("扫码发券")]
        QrCode = 2,

        /// <summary>
        /// 长效二维码发券
        /// </summary>
        [Description("长效二维码发券")]
        LongTermQRCode = 3
    }
}
