using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class CouponComboineUseCheckModel
    {
        /// <summary>
        /// 活动规则Id
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 总优惠金额【元】
        /// </summary>
        public decimal ReduceMoney { get; set; }
    }
}
