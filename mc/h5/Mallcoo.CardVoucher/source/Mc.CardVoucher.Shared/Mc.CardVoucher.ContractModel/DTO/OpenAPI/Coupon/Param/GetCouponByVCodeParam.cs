using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon
{
    /// <summary>
    /// 通过券码获取券信息接口[入参]
    /// </summary>
    public class GetCouponByVCodeParam : BaseParam
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 商户ID【选填】
        /// </summary>
        public long ShopID { get; set; }
    }
}
