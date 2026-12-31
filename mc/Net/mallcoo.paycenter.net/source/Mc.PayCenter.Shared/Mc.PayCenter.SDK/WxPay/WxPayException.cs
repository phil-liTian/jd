using System;

namespace Mc.PayCenter.SDK.WxPay
{
    public class WxPayException:Exception
    {
        public WxPayException(string msg) : base(msg)
        {
        }

        
    }
}
