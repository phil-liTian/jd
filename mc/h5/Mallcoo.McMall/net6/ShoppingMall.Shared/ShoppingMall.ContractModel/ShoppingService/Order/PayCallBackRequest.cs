using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    /// <summary>
    /// 支付回调
    /// </summary>
    public class PayCallBackRequest: BaseRequest
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo
        {
            get;
            set;
        }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime
        {
            get;
            set;
        }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount
        {
            get;
            set;
        }

        /// <summary>
        /// 支付渠道 1微信公众号支付 2支付宝收银台支付 3微信APP支付 4支付宝APP支付
        /// </summary>
        public int PayChannel
        {
            get;
            set;
        }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId
        {
            get;
            set;
        }


        /// <summary>
        /// 验签
        /// </summary>
        public string Sign { get; set; }
    }
}
