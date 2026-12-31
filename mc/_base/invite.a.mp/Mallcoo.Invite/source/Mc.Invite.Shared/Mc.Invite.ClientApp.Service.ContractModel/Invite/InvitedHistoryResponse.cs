using Mc.Invite.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    public class InvitedHistoryResponse : ResponseModel<InvitedHistoryModel>
    {
    }
    public class InvitedHistoryModel
    {
        /// <summary>
        /// 每次奖励所需邀请人数
        /// </summary>
        public int InviteCount { get; set; }
        /// <summary>
        /// 最大奖励次数
        /// </summary>
        public int LimitCount { get; set; }
        /// <summary>
        /// 已奖励次数
        /// </summary>
        public long RewardCount { get; set; }
        public List<InvitedHistoryItemModel> List { get; set; }
    }
    public class InvitedHistoryItemModel
    {
        public string InviteNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string DateTime { get; set; }
        public RewardStatus RewardStatus { get; set; }
        /// <summary>
        /// 邀新记录状态
        /// </summary>
        public Enum.invite.InvitingRecordStatus RecordStatus { get; set; } = Enum.invite.InvitingRecordStatus.InviteSuccess;
    }
}
