using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK
{
    public interface IPayNewNotify : IPayNotify
    {
        PaymentNewNotify ToPaymentNotify(int channel);
    }
}
