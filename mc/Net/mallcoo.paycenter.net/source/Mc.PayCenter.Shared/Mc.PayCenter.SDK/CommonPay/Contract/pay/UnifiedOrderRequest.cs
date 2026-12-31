using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.CommonPayRequest
{
    public class UnifiedOrderRequest : ChannelBaseRequest
    {
        /// <summary>
        /// 订单数据
        /// </summary>
        public ChannelPaymentOrder PaymentOrder { get; set; }
        /// <summary>
        /// 账号数据
        /// </summary>
        public ChannelCommonAccount CommonAccount { get; set; }
        /// <summary>
        /// 用户数据，主要用来表示订单数据
        /// </summary>
        public ChannelUserIdentity UserIdentity { get; set; }
        /// <summary>
        /// 行为数据
        /// </summary>
        public ChannelBehavior Behavior { get; set; }
    }
}
