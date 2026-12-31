using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.PaPay.Models
{
    public class PaPayBase
    {
        [HttpParam("version")]
        public string Version { get; set; }
        [HttpParam("charset")]
        public string Charset { get; set; }
        [HttpParam("signMethod",false)]
        public string SignMethod { get; set; }
        [HttpParam("signature",false)]
        public string Signature { get; set; }
        
        public string PayKey { get; set; }
        public void InitRequest(object order, PaPayAccount account)
        {
            PayKey = account.PayKey;
            InitOrder(order, account);
        }
        public virtual void InitOrder(object order, PaPayAccount account)
        {
        }
        public PaPayBase()
        {
            Version = "1.0.0";
            Charset = "UTF-8";
            SignMethod = "SHA-256";
        }
    }
}
