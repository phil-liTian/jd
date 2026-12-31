using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    public enum OccupyStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        None = 0,
        /// <summary>
        /// 预占用成功
        /// </summary>
        PreSuccess = 1,
        /// <summary>
        /// 成功
        /// </summary>
        Success = 2,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 3,
    }
}