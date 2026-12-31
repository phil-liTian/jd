using System;

namespace Mc.PayCenter.SDK.AliPay
{
    public class AliPayException:Exception
    {
        public AliPayException(string msg) : base(msg)
        {
        }
    }
}
