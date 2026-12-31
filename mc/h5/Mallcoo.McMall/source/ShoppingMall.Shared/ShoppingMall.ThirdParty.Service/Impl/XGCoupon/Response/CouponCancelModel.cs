using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Response
{
    /// <summary>
    /// 券码作废
    /// </summary>
    public class CouponCancelModel
    {
        /// <summary>
        /// 券投放批次号
        /// </summary>
        public string postRefId { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }
    }
}
