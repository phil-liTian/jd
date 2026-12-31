using Mc.Custom.Enum.invite;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Invite
{
    /// <summary>
    /// 邀请成功
    /// </summary>
    public class InvitSuccessRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 邀新记录状态
        /// </summary>
        public InvitingRecordStatus RecordStatus { get; set; } = InvitingRecordStatus.InviteSuccess;

        /// <summary>
        /// 邀请记录类型，邀新还是邀付费
        /// </summary>
        public Enum.InviteRecordType InviteType { get; set; } = Enum.InviteRecordType.OpenCard;

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},inviteid:{InvitedUID}";
        }
    }
}
