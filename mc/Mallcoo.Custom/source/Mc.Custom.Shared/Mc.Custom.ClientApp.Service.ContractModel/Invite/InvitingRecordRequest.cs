using Mc.Custom.Enum;
using Mc.Custom.Enum.invite;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Invite
{
    public class InvitingRecordRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string InviteNo { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    /// <summary>
    /// 邀请记录详情(被邀请人必填)
    /// </summary>
    public class InvitingRecordDetailsRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 被邀请人ID（必填）
        /// </summary>
        public long BeInviteUID { get; set; }
        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }
    }
    /// <summary>
    /// 邀请记录详情
    /// </summary>
    public class InvitingRecordModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请记录类型，邀新还是邀付费
        /// </summary>
        public InviteRecordType InviteType { get; set; } = InviteRecordType.OpenCard;

        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 邀请成功时间
        /// </summary>
        public DateTime InviteTime { get; set; }
        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }
        /// <summary>
        /// 被邀请人ID
        /// </summary>
        public long BeInviteUID { get; set; }
        /// <summary>
        /// 奖励状态
        /// </summary>
        public RewardStatus RewardStatus { get; set; }

        /// <summary>
        /// 被邀请人奖励状态
        /// </summary>
        public RewardStatus BeRewardStatus { get; set; }
        /// <summary>
        /// 邀新记录状态
        /// </summary>
        public InvitingRecordStatus RecordStatus { get; set; } = InvitingRecordStatus.InviteSuccess;
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }

    }
    /// <summary>
    /// 更新邀请记录信息
    /// </summary>
    public class UpdatetInvitingRecordRequest : BaseMallIdRequest
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 邀请成功时间(不传表示不更新)
        /// </summary>
        public DateTime? InviteTime { get; set; }
        /// <summary>
        /// 邀新记录状态(不传表示不更新)
        /// </summary>
        public InvitingRecordStatus? RecordStatus { get; set; } 
    }
}
