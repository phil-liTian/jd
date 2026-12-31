using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [撤销核销接口]返回结果
    /// </summary>
    public class CancelUseModel
    {
        /// <summary>
        /// 撤销券操作结果集合
        /// </summary>
        public List<CouponInfo_CancelVerifi> CouponInfoList { get; set; }

        /// <summary>
        /// [撤销核销接口]返回结果
        /// </summary>
        public CancelUseModel()
        {
            CouponInfoList = new List<CouponInfo_CancelVerifi>();
        }
    }
}
