using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// POS盒子查询已被核销的券明细实体
    /// </summary>
    public class QueryShopVerifyCouponEntity
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }

        /// <summary>
        /// 卡券被核销时间
        /// </summary>
        public DateTime VerifyDate { get; set; }

        /// <summary>
        /// 卡券编号
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

    }
}
