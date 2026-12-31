using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付合单完成通知业务系统
    /// </summary>
    public class AppPayNewNotify : AppPayNotify
    {
        /// <summary>
        /// 订单支付信息
        /// </summary>
        public List<OrderPayNotify> OrderPayNotify { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class OrderPayNotify
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 支付渠道
        /// 1微信公众号支付
        /// 2支付宝收银台支付
        /// 3微信APP支付
        /// 4支付宝APP支付
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }



    }
}
