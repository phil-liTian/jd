using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取券模板集合 入参
    /// </summary>
    public class GetCouponRuleListParam : BaseParam
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetCouponRuleList_In> GetCouponRuleInList { get; set; }
    }
}
