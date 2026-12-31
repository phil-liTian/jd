using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK
{
    public interface IPayNotify
    {
        PaymentNotify ToPaymentNotify(int channel);
        int GetAccountVersion();
        string GetOutTradeNo();
        decimal GetAmount();
    }
}
