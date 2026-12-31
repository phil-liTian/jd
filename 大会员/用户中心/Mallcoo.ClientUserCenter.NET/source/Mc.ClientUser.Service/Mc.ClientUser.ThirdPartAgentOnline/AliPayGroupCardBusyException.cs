using System;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public sealed class AliPayGroupCardBusyException : InvalidOperationException
    {
        public AliPayGroupCardBusyException() : base("支付宝集团卡正在处理，请重试") { }
    }
}
