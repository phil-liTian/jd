using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据券模板ID集合获取对应的券模板完整信息集合 入参
    /// </summary>
    public class GetRuleListByIDsParam : BaseParam
    {
        /// <summary>
        /// 券模板ID集合
        /// </summary>
        public List<long> RuleIDs { get; set; }
    }
}
