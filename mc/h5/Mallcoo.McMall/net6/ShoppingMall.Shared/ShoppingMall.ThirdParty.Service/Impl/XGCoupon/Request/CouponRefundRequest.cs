using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request
{
    /// <summary>
    /// 团券退款
    /// </summary>
    public class CouponRefundRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public string organizationRefId { get; set; }

        /// <summary>
        /// 券模板编码
        /// </summary>
        public string templateRefId { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 外部售券单号--- 外部售券单号，保证唯一
        /// </summary>
        public string outBizNo { get; set; }

        /// <summary>
        /// 实退金额
        /// </summary>
        public string refundAmount { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public string refundTime { get; set; }
    }
}
