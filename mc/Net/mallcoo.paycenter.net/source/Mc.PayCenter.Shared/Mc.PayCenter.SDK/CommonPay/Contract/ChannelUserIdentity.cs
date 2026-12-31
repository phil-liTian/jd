using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelUserIdentity
    {
        /// <summary>
        /// 猫酷系统中的userId
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 支付渠道里面的openId
        /// </summary>
        public string OpenId { get; set; }
    }
}
