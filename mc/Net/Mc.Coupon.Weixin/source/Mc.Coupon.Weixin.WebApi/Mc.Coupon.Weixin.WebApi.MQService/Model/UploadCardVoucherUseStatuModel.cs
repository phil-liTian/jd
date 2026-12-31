using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.MQService.Model
{
    public class UploadCardVoucherUseStatuModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户关联ID【微信OpenID、支付宝OpenID、……】
        /// </summary>
        public string UserRefID { get; set; }

        /// <summary>
        /// 验证码（券平台自己的码）
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }
    }
}