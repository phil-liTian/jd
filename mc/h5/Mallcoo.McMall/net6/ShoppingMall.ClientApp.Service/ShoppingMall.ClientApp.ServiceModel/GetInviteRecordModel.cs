using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
  

    /// <summary>
    /// 邀请记录接口出参
    /// </summary>
    public class GetInviteRecordDto
    {
        /// <summary>
        /// 刷新时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string RefreshTime { get; set; }

        /// <summary>
        /// 邀请记录
        /// </summary>
        public List<GetInviteRecordModel> List { get; set; }

        public GetInviteRecordDto() {
            List = new List<GetInviteRecordModel>();
        }
    }

    /// <summary>
    /// 获取邀请好友记录
    /// </summary>
    public class GetInviteRecordModel
    {
        /// <summary>
        /// 被邀请人
        /// </summary>
        public string Invitee { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string InviteeMoblie { get; set; }

        /// <summary>
        /// 被邀请人头像
        /// </summary>
        public string InviteeAvatar { get; set; }

        /// <summary>
        /// 邀请成功时间
        /// </summary>
        public DateTime InviteTime { get; set; }

    }
}
