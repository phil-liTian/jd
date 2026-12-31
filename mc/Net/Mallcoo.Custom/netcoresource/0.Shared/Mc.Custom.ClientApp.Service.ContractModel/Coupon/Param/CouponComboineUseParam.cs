using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class CouponComboineUseParam : CouponComboineUseCheckParam
    {
        /// <summary>
        /// 券组合规则Id
        /// </summary>
        public long RuleId { get; set; }
    }
}
