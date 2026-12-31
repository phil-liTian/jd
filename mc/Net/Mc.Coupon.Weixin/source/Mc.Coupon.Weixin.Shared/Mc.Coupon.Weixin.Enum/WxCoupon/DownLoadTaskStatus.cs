using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 下载任务状态
    /// </summary>
    public enum DownloadTaskStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        Initial = 0,
        /// <summary>
        /// 正在下载
        /// </summary>
        Downloading = 1,
        /// <summary>
        /// 下载完成
        /// </summary>
        DownloadSuccess = 2,
        /// <summary>
        /// 下载失败
        /// </summary>
        DownLoadFaild = 3,
        /// <summary>
        /// 已执行下载，但没有对应的数据
        /// </summary>
        DownloadDataIsNull = 4,
    }
}