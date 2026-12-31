using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong
{
    /// <summary>
    /// 集团券分配商场结果DTO
    /// </summary>
    public class GetRuleDistribPageModel
    {
        /// <summary>
        /// 券模板主键ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 已分配至商场库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 商场剩余可用库存
        /// </summary>
        public long StoreOverCount { get; set; }
    }
}
