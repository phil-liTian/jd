using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    /// <summary>
    /// 邀请成功
    /// </summary>
    public class InvitSuccessRequest : RequestModel, MQ.IMQRequestWithMallID, ISearchKey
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
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
        /// <summary>
        /// 开卡来源商场名称
        /// </summary>
        public string SourceMallName { get; set; }

        public long GetMallID()
        {
            return MallID;
        }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},inviteid:{InvitedUID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WeChatInvitSuccessRequest : RequestModel, MQ.IMQRequestWithMallID, ISearchKey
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
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
       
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
