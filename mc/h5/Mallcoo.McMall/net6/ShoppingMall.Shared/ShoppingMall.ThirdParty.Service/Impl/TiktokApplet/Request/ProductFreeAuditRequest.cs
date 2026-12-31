using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{

    /// <summary>
    /// 免审修改商品接口
    /// </summary>
    public class ProductFreeAuditRequest
    {
        /// <summary>
        /// 商品id (商品id或商品外部id 选其一）
        /// </summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品外部id (商品id或商品外部id 选其一）
        /// </summary>
        [JsonProperty("out_id")]
        public string OutId { get; set; }

        /// <summary>
        ///  售卖结束时间，时间戳，单位秒
        /// </summary>

        [JsonProperty("sold_end_time")]
        public long? SoldEndTime { get; set; }

        /// <summary>
        /// 总库存
        /// </summary>
        [JsonProperty("stock_qty")]
        public long? StockQty { get; set; }

        /// <summary>
        /// "传入时服务商须与该商家满足商服关系、技术服务商必传、标准代运营服务商必传、ka自研开发者必传"
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }
    }
}
