using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    /// <summary>
    /// 学生邀新 认证成功
    /// </summary>
    public class StudentInvitSuccessRequest : RequestModel, MQ.IMQRequestWithMallID, ISearchKey
    {

        /// <summary>
        /// 商场id
        /// </summary>

        [JsonPropertyName("mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        [JsonPropertyName("beInvitedUserId")]
        public long BeInvitedUserId { get; set; }

        [JsonPropertyName("uId")]
        public long UID 
        {
            get => BeInvitedUserId;
            set => BeInvitedUserId = value;
        }


        /// <summary>
        /// 开卡时间
        /// </summary>
        [JsonPropertyName("authTime")]
        public DateTime AuthTime { get; set; }

        [JsonPropertyName("applyTime")]
        public DateTime ApplyTime 
        {
            get => AuthTime;
            set => AuthTime = value;
        }

        /// <summary>
        /// 邀请人UID
        /// </summary>

        [JsonPropertyName("inviteUserId")]
        public long InviteUserId { get; set; }

        [JsonPropertyName("invitedUID")]
        public long InvitedUID
        {
            get => InviteUserId;
            set => InviteUserId = value;
        }


        /// <summary>
        /// 认证来源
        /// </summary>
        [JsonPropertyName("authSource")]
        public long AuthSource { get; set; }
        /// <summary>
        /// 认证来源描述
        /// </summary>
        [JsonPropertyName("authSourceDesc")]
        public string AuthSourceDesc { get; set; }


        /// <summary>
        /// 自定义参数
        /// 可用于存储额外的、非标准的信息
        /// 格式和内容根据具体需求而定
        /// </summary>
        [JsonPropertyName("customParam")]
        public string CustomParam { get; set; }

        public long GetMallID()
        {
            return MallID;
        }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},inviteid:{InvitedUID}";
        }
    }

}
