using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.MQ.PublishBody
{
    /// <summary>
    /// 电商邀请成功消息推送 Body
    /// </summary>
    public class InviteSuccessNotifyBody
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///邀请人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邀请人姓名
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 被邀请人UID
        /// </summary>
        public long InviteeUID { get; set; }


        /// <summary>
        /// 被邀请人UID
        /// </summary>
        public string InviteeMobile { get; set; }

        /// <summary>
        /// 被邀请人姓名
        /// </summary>
        public string InviteeName { get; set; }

        /// <summary>
        /// 邀请成功时间
        /// </summary>
        public DateTime SuccessTime { get; set; }
    }
}
