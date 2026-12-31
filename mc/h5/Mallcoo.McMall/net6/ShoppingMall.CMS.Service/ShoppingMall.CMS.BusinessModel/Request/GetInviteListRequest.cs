using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取邀请记录列表
    /// </summary>
    public class GetInviteListRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviterID { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string InviterMoblie { get; set; }

        /// <summary>
        /// 被邀请人
        /// </summary>
        public long InviteeID { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string InviteeMoblie { get; set; }

        public GetInviteListRequest()
        {

        }
    }
}
