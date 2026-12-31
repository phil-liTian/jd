using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity
{
    public class CouponComboineUse_CouponInfoItemModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 减免金额
        /// </summary>
        public decimal ReduceMoney { get; set; }
        /// <summary>
        /// 抵扣条件
        /// </summary>
        public decimal Deductible { get; set; }
    }
}
