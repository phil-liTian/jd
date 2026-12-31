using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取可用券模板【对应到CouponCenter.Service中的InnerGetRulesModel出参】
    /// </summary>
    public class GetRulesModel
    {
        /// <summary>
        /// 券信息集合
        /// </summary>
        public List<GetRules_Out> GetRulesList { get; set; }

        /// <summary>
        /// 数据总数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetRulesModel()
        {
            GetRulesList = new List<GetRules_Out>();
        }
    }
}
