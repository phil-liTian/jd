using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 券核销入参
    /// </summary>
    public class UseCouponRequest : LappBaseParam
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
}
