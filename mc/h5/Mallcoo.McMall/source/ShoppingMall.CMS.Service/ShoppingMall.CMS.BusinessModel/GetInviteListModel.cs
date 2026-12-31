using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取邀请记录返回实体
    /// </summary>
    public class GetInviteListModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 邀请人
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string Moblie { get; set; }

        /// <summary>
        /// 被邀请人
        /// </summary>
        public long InviteeUID { get; set; }

        /// <summary>
        /// 被邀请人
        /// </summary>
        public string Invitee { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string InviteeMoblie { get; set; }

        /// <summary>
        /// 订单数
        /// </summary>
        public long OrderNum { get; set; }

        /// <summary>
        /// 总金额(不包括退款金额但是包括售后金额)
        /// </summary>
        public double TotalAmount { get; set; }


        /// <summary>
        /// 邀请成功时间
        /// </summary>
        public DateTime InviteTime { get; set; }
    }
}
