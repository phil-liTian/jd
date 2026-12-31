using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 撤销核销
    /// 已分账的不可再撤销。
    /// </summary>
    public class VerifyCancelRequest
    {

        /// <summary>
        /// 代表券码一次核销的唯一标识
        /// </summary>
        [JsonProperty("verify_id")]
        public string VerifyId { get; set; }

        /// <summary>
        /// 代表一张券码的标识
        /// </summary>
        [JsonProperty("certificate_id")]
        public string CertificateId { get; set; }

        /// <summary>
        /// 需要撤销的certificate_id所属的订单id
        /// </summary>
        [JsonProperty("order_id")]
        public string OrderId { get; set; }
    }

    
}
