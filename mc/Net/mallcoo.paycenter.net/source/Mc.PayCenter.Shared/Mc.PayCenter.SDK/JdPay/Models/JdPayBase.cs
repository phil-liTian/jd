using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    public class JdPayBase
    {
        [HttpParam("version")]
        [JsonProperty("version")]
        public string Version { get; set; }

        [HttpParam("sign",false)]
        [JsonProperty("sign")]
        public string Sign { get; set; }

        public void InitRequest(object order, JdPayAccount account)
        {
            InitOrder(order, account);
        }
        public virtual void InitOrder(object order, JdPayAccount account)
        {
        }
        public JdPayBase()
        {
            Version = "V2.0";
        }
    }
}
