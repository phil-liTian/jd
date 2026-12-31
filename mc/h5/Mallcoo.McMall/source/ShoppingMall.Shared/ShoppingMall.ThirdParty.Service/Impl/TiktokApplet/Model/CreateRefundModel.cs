using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 退款
    /// </summary>
    public class CreateRefundModel : TiktokAppletBaseModel
    {

        /// <summary>
        /// 抖音开放平台交易系统内部退款单号
        /// </summary>
        [JsonProperty("refund_id")]
        public string RefundId { get; set; }
    }
}
