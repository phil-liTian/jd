using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 核销详情[券核销接口]【输入】
    /// </summary>
    public class UseCoupon_Input
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }
    }
}
