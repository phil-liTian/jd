using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    public class CommonPayNotice : PaymentNotify, IPayNotify
    {
        public decimal Amount { get; set; }


        public int GetAccountVersion()
        {
            return AccountVersion;
        }

        public decimal GetAmount()
        {
            return Amount;
        }

        public string GetOutTradeNo()
        {
            return OutTradeNo;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return this;
        }
    }
}
