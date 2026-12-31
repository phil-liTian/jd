using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 撤销核销 出参
    /// 注：需要判断CouponInfoList中的每一条卡券的Code来确认是否可以撤销核销
    /// </summary>
    public class CancelVerifiCheckModel
    {
        /// <summary>
        /// 检查的卡券的返回结果集
        /// </summary>
        public List<CouponInfo_CancelVerifiCheck> CouponInfoList { get; set; }
    }
}
