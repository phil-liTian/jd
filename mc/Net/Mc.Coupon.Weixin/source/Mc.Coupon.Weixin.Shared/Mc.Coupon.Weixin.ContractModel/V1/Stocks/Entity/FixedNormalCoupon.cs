using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{

    /// <summary>
    /// 固定面额券
    /// </summary>
    public class FixedNormalCoupon
    {
        /// <summary>
        /// 面额，单位分
        /// </summary>
        public int coupon_amount { get; set; }
        /// <summary>
        /// 使用券金额门槛，单位分
        /// </summary>
        public int transaction_minimum { get; set; }
    }
}
