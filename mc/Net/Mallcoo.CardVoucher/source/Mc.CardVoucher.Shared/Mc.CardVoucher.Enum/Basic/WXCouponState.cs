using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 微信卡券状态
    /// </summary>
    [Description("微信卡券状态")]
    public enum WXCouponState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        NORMAL = 1,

        /// <summary>
        /// 已核销
        /// </summary>
        [Description("已核销")]
        CONSUMED = 2,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        EXPIRE = 3,

        /// <summary>
        /// 转赠中
        /// </summary>
        [Description("转赠中")]
        GIFTING = 4,

        /// <summary>
        /// 转赠成功
        /// </summary>
        [Description("转赠成功")]
        GIFT_SUCC = 5,

        /// <summary>
        /// 转赠超时
        /// </summary>
        [Description("转赠超时")]
        GIFT_TIMEOUT = 6,

        /// <summary>
        /// 已删除
        /// </summary>
        [Description("已删除")]
        DELETE = 7,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        UNAVAILABLE = 8,
    }
}
