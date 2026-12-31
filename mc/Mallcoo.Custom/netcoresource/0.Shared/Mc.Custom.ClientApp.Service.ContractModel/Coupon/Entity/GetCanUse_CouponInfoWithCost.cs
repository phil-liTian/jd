using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity
{
    public class GetCanUse_CouponInfoWithCost : GetCanUse_CouponInfo
    {
        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }
        /// <summary>
        /// 单张成本
        /// </summary>
        public double SingleCosts { get; set; }
    }
}
