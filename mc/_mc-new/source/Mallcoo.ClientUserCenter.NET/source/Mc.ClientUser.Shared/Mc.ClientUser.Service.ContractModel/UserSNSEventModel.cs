using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class UserSNSEventModel
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 各个授权SNS的唯一标识
        /// </summary>
        public string OauthID { get; set; }

        /// <summary>
        /// 微信公共账号
        /// </summary>
        public string WeixinID { get; set; }

        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }

        /// <summary>
        /// SNS事件
        /// </summary>
        public SNSEventType Event { get; set; }

        /// <summary>
        /// 票据标识
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 票据ID | 11000001
        /// </summary>
        public string TicketID { get; set; }
    }

    public class AddUserSNSEventRequest : RequestModel
    {
        public UserSNSEventModel UserSNSEvent { get; set; }
    }
}
