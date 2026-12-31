using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 根据券规则ID集合获取其对应的券规则信息集合入参
    /// </summary>
    public class GetRuleByIDParam : BaseParam
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long ID { get; set; }
    }
}
