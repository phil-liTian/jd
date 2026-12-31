using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 下载数据的处理状态
    /// </summary>
    public enum DownloadDataStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        None = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        Doing = 1,
        /// <summary>
        /// 处理完毕
        /// </summary>
        Done = 2
    }
}
