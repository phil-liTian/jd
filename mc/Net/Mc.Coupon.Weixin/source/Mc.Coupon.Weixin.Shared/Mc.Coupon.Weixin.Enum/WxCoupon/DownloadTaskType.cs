using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 下载任务类型
    /// </summary>
    public enum DownloadTaskType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None = 0,
        /// <summary>
        /// 下载批次核销明细
        /// </summary>
        StockUseFlow = 1,
        /// <summary>
        /// 下载批次退款明细
        /// </summary>
        StockRefundFlow = 2,

    }
}
