using Mc.Invite.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    public class InviteRewardRecordResponse : ResponseModel<IEnumerable<InviteRewardRecordModel>>
    {

    }

    public class InviteRewardRecordModel
    {
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType Type { get; set; }
        /// <summary>
        /// ItemID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// 发放奖励时间
        /// </summary>
        public DateTime RewardTime { get; set; }
        /// <summary>
        /// 游戏机会地址
        /// </summary>
        public string Url { get; set; }
    }
}
