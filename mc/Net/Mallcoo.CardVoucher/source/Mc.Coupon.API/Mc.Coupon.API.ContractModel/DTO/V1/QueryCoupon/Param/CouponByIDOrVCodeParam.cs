using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据CouponID或VCode获取指定券的明细 入参
    /// </summary>
    public class CouponByIDOrVCodeParam : BaseParam
    {
        /// <summary>
        /// MallID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID【与VCode二选一】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券码【与CouponID二选一】
        /// </summary>
        public string VCode { get; set; }
    }
}
