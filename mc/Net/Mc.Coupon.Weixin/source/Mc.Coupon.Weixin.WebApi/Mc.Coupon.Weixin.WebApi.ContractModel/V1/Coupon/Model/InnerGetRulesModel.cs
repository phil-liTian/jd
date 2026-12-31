using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 获取券信息 内部接口  分页查询返回
    /// </summary>
    public class InnerGetRulesModel
    {
        /// <summary>
        /// 券信息集合
        /// </summary>
        public List<InnerGetRules_Out> GetRulesList { get; set; }
        /// <summary>
        /// 数据总数量
        /// </summary>
        public long Count { get; set; }

        public InnerGetRulesModel()
        {
            GetRulesList = new List<InnerGetRules_Out>();
        }

    }
}
