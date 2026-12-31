using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine
{
    /// <summary>
    /// 券组合核销 - 使用
    /// </summary>
    public class CouponComboineUseResponse : ResponseModel<CouponComboineUseResponseModel>
    {

    }
    public class CouponComboineUseResponseModel
    {
        /// <summary>
        /// 抵扣金额
        /// </summary>
        public decimal ReduceMoney { get; set; }
    }
}
