using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request
{
    /// <summary>
    /// 券发放通知
    /// </summary>
    public class CouponSendNotifyRequest
    {
        /// <summary>
        /// 批次号  券投放批次号
        /// </summary>
        public string postRefId { get; set; }

        /// <summary>
        /// 用户领券所对应的商场-用户领券所对应的商场
        /// </summary>
        public string organizationRefId { get; set; }

        /// <summary>
        /// 券码-用户领取的券码
        /// </summary>
        public string voucherCode { get; set; }

        /// <summary>
        /// 手机号-领券人手机号
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 发放业务流水号-发放流水号，保证唯一性
        /// </summary>
        public string bizNo { get; set; }
    }
}
