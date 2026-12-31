using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 根据券规则ID集合获取其对应的券规则信息集合入参
    /// </summary>
    public class GetRuleListByIDsParam : BaseParam
    {
        /// <summary>
        /// 券规则ID集合
        /// </summary>
        public IEnumerable<long> RuleIDs { get; set; }
    }
}
