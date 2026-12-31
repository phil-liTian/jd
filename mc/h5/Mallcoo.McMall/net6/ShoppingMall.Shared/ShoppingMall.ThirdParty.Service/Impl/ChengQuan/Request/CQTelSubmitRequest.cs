using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request
{
    /// <summary>
    /// 话费下单接口
    /// </summary>
    public class CQTelSubmitRequest:CQBaseRequest
    {
        /// <summary>
        /// 商户提交的订单号，最长32位(商户保证其唯一性)
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 充值手机号码
        /// </summary>
        public string recharge_number { get; set; }

        /// <summary>
        /// 充值面值(单位：分)
        /// </summary>
        public int price { get; set; }

        /// <summary>
        /// 橙券主动通知订单结果地址
        /// </summary>
        public string notify_url { get; set; }
    }
}
