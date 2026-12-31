using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    public enum WxStockStatus
    {
        /// <summary>
        /// 未激活
        /// </summary>
        [Description("未激活")]
        unactivated = 0,
        /// <summary>
        /// 审核中
        /// </summary>
        [Description("审核中")]
        audit = 1,
        /// <summary>
        /// 运行中
        /// </summary>
        [Description("运行中")]
        running = 2,
        /// <summary>
        /// 已暂停
        /// </summary>
        [Description("已暂停")]
        paused = 3,
        /// <summary>
        /// 已停止
        /// </summary>
        [Description("已停止")]
        stoped = 4,
    }
}