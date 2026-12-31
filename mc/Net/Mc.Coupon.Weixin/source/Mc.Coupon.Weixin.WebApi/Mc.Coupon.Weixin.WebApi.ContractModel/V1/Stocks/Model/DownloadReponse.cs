using Mc.Coupon.Weixin.Enum.WxCoupon;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks
{
    /// <summary>
    /// 下载接口返回
    /// </summary>
    public class DownloadResponse
    {
        /// <summary>
        /// oss文件地址
        /// </summary>
        public string OssUrl { get; set; }
        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 相关券的数量
        /// </summary>
        public long CouponCount { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public long Amount { get; set; }
    }
}