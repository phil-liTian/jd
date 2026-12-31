using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{

    public class RewardRuleRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long LID { get; set; }
    }

    public class RegSuccessRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long LID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}-{LID}-{UID}";
        }
    }
}
