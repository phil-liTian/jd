using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Audit
{
    /// <summary>
    /// 获取要审核的券模板相关信息 返回Model
    /// </summary>
    public class GetAuditRuleInfoModel
    {
        /// <summary>
        /// 更正之前的券模板信息
        /// </summary>
        public RuleEditVerifyModel RuleBefore { get; set; }

        /// <summary>
        /// 更正之后的券模板信息
        /// </summary>
        public RuleEditVerifyModel RuleAfter { get; set; }

        /// <summary>
        /// 是否做过更正
        /// </summary>
        public bool IsAdjust { get; set; }

        /// <summary>
        /// 审核记录
        /// </summary>
        public AuditRecordModel AuditRecord { get; set; }
    }

    /// <summary>
    /// 审核记录Model
    /// </summary>
    public class AuditRecordModel
    {
        /// <summary>
        /// 审核结果
        /// </summary>
        public ActiveStatus ResultStatus { get; set; }

        /// <summary>
        /// 审核结果描述
        /// </summary>
        public string ResultStatusDesc { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string Opinion { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理，false：未处理）
        /// </summary>
        public bool IsProcessed { get; set; }

        /// <summary>
        /// 创建人名
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
