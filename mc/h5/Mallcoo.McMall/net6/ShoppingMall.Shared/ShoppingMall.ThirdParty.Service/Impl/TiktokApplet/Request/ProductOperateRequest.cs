using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 上下架商品
    /// </summary>
    public class ProductOperateRequest
    {
        /// <summary>
        /// 商品id(product_id和out_id至少必填其中一项）
        /// </summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品第三方id
        /// </summary>
        [JsonProperty("out_id")]
        public string OutId { get; set; }

        /// <summary>
        /// 1-上线 2-下线
        /// </summary>
        [JsonProperty("op_type")]
        public long OpType { get; set; }

        /// <summary>
        /// 商家ID；传入时服务商须与该商家满足授权关系；  技术服务商必传;   标准代运营服务商必传;    ka自研开发者必传
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }
    }
}
