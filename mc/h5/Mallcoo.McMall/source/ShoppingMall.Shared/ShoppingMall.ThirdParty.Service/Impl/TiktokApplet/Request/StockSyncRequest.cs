using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 同步库存
    /// </summary>
    public class StockSyncRequest
    {
        /// <summary>
        /// 商品id(若有第三方id可不传）
        /// </summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品第三方id
        /// </summary>
        [JsonProperty("out_id")]
        public string OutId { get; set; }

        /// <summary>
        /// 库存信息
        /// </summary>
        [JsonProperty("stock")]
        public StockStruct Stock { get; set; }

        /// <summary>
        /// "商家ID；传入时服务商须与该商家满足授权关系；"
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }
    }
}
