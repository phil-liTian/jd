using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelCommonAccount
    {
        public string MerchantNo { get; set; }
        public string AppId { get; set; }
        public int PayAccountVersion { get; set; }
        public string AccountId { get; set; }
        public string AccountDocument { get; set; }
        public string PayNotifyUrl { get; set; }
        public string FinishUrl { get; set; }
        /// <summary>
        /// 需要在退款相关订单里面传入此地址
        /// </summary>
        public string RefundNotifyUrl { get; set; }
    }
}
