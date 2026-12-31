using Mc.Coupon.Weixin.Enum.WxCoupon;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks
{
    /// <summary>
    /// 下载参数
    /// </summary>
    public class DownloadParm : BaseParam
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 批次ID
        /// </summary>
        public string StockId { get; set; }
        /// <summary>
        /// 下载任务类型
        /// </summary>
        public DownloadTaskType TaskType { get; set; }
    }
}