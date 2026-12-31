using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class IsBetaUserBindRequest : BaseMallIdRequest
    {
        /// <summary>
        /// uid
        /// </summary>
        public long UserID { get; set; }

        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}，uid:{UserID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ReceiveRewardsByRuleNoRequest : BaseMallIdRequest
    {
        /// <summary>
        /// uid
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 奖励规则编号
        /// </summary>
        public string RuleNo { get; set; }

        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}，uid:{UserID}";
        }

    }

}
