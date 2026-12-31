using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Rule
{
    /// <summary>
    /// 新增券模板返回Model
    /// </summary>
    public class AddRuleModel
    {
        /// <summary>
        /// 新增的券模板ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 新增的券模板编号
        /// </summary>
        public string RuleNo { get; set; }
    }
}
