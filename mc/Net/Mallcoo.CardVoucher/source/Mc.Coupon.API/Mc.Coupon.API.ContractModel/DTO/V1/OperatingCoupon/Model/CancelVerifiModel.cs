using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券撤销核销 出参
    /// </summary>
    public class CancelVerifiModel
    {
        /// <summary>
        /// 撤销券操作结果集合
        /// </summary>
        public List<CouponInfo_CancelVerifi> CouponInfoList { get; set; }
    }
}
