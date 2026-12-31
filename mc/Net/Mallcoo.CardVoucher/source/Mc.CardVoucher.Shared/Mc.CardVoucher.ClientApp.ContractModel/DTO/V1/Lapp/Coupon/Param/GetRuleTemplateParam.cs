using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 获取券规则展示模板数据
    /// </summary>
    public class GetRuleTemplateParam : LappBaseParam
    {
        /// <summary>
        /// 券规则ID【与 PICMID 二选一】
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 投放ID【与 RuleID 二选一】
        /// </summary>
        public long PICMID { get; set; }
    }
}
