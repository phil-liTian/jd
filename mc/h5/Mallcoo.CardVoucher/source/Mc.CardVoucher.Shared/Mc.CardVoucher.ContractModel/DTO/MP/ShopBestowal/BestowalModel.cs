using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal
{
    /// <summary>
    /// 确认赠与（支持批量赠与） 接口返回Model
    /// </summary>
    public class BestowalModel
    {
        /// <summary>
        /// 赠与的券模板ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 接收赠与的券模板ID
        /// </summary>
        public long ReRuleID { get; set; }

        /// <summary>
        /// 赠与结果（1：成功，其它值：失败）
        /// </summary>
        public Code Code { get; set; }

        /// <summary>
        /// 赠与结果的说明
        /// </summary>
        public string Msg { get; set; }
    }
}
