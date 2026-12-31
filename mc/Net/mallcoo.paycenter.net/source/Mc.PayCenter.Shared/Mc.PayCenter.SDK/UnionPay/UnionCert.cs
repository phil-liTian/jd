using Org.BouncyCastle.Crypto;

namespace Mc.PayCenter.SDK.UnionPay
{
    public class UnionCert
    {
        public string SerialNumber { get; set; }
        public AsymmetricKeyParameter PrivateKey { get; set; }
    }
}
