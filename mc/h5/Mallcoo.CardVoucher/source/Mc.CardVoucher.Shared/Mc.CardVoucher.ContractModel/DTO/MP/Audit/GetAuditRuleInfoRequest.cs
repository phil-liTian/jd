using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Audit
{
    /// <summary>
    /// 获取要审核的券模板相关信息 接口入参
    /// </summary>
    public class GetAuditRuleInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long RuleID { get; set; }
    }
}
