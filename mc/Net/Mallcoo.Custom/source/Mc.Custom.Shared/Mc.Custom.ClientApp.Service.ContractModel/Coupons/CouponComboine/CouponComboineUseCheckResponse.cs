using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine
{
    public class CouponComboineUseCheckResponse : ResponseModel<CouponComboineUseCheckResponseModel>
    {

    }
    public class CouponComboineUseCheckResponseModel
    {
        /// <summary>
        /// 规则Id
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 抵扣金额
        /// </summary>
        public decimal ReduceMoney { get; set; }
    }
}
