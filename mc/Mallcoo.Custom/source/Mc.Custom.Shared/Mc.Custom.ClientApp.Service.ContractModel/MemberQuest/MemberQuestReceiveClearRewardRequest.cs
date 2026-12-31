using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberQuest
{
    public class MemberQuestReceiveClearRewardRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 奖励记录ID
        /// </summary>
        public long RewardID { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public Mc.Custom.Enum.MemberQuest.MemberQuestRewardType RewardType { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},rid:{RewardID}";
        }
    }
}
