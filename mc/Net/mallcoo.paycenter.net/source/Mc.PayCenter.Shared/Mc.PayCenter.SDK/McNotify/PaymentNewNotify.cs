using Mc.PayCenter.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 合单支付通知需要的支付参数
    /// </summary>
    public class PaymentNewNotify : PaymentNotify, IPayNewNotify
    {
        /// <summary>
        /// 通知支付单信息
        /// </summary>
        public List<SubOrderNotify> SubOrders { get; set; }

        /// <summary>
        /// 平台服务商ID
        /// </summary>
        public long SPAccountId { get; set; }

        //public PaymentNotify ToPaymentNotify(int channel)
        //{

        //}

        public int GetAccountVersion()
        {
            return 1;
        }

        public string GetOutTradeNo()
        {
            return OutTradeNo;
        }

        public decimal GetAmount()
        {
            return SubOrders.Sum(l => l.Amount);
        }

        PaymentNewNotify IPayNewNotify.ToPaymentNotify(int channel)
        {
            return this as PaymentNewNotify;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            throw new NotImplementedException();
        }
    }

    public class SubOrderNotify
    {
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 购买者ID
        /// </summary>
        public string Buyer { get; set; }

        /// <summary>
        /// 购买者Userid
        /// </summary>
        public string BuyerUid { get; set; }

        /// <summary>
        /// 商家订单号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }

    }
}
