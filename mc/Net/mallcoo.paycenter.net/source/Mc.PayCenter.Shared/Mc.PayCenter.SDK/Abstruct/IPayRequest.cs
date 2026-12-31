using Mc.PayCenter.SDK.UnionPay;

namespace Mc.PayCenter.SDK.Abstruct
{
    public interface IPayRequest
    {
        UnionCert Cert { get; set; }
        void InitRequest(object order,object account);
    }
}
