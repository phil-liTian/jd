using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询单张券的基本信息入参
    /// </summary>
    public class QuerySingleCouponParam : BaseParam
    {
        /// <summary>
        /// 卡券信息ID【与VCode二选一】
        /// </summary>
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 卡券的VCode【与CardVoucherInfoID二选一】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 如果商户券，商户ID必传；如果是商场券，商户ID请传默认值0
        /// </summary>
        public long ShopID { get; set; }

    }
}
