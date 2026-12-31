using Mc.CardVoucher.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Audit
{
    /// <summary>
    /// 券模板审核接口入参
    /// </summary>
    public class AuditRuleRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 审核结果
        /// </summary>
        public ActiveStatus ResultStatus { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string Opinion { get; set; }
    }
}
