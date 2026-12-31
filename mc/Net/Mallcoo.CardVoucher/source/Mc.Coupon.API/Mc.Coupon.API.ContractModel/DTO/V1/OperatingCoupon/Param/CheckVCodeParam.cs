using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 校验VCode入参
    /// </summary>
    public class CheckVCodeParam
    {
        /// <summary>
        /// VCode
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 核销来源（如果传入，则会做“券适用业务渠道检查”，请所有调用此接口的业务都加上）
        /// </summary>
        public CouponChangeChannelV2? ChangeChannel { get; set; }

        /// <summary>
        /// 初始化
        /// </summary>
        public CheckVCodeParam()
        {
        }
    }
}
