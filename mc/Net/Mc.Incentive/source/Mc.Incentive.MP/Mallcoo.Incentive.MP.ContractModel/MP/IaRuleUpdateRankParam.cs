using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel.MP
{
    /// <summary>
    /// 修改高级规则排序权重 接口入参DTO
    /// </summary>
    public class IaRuleUpdateRankParam
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long MGroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 高级规则ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }
    }
}
