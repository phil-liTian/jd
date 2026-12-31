using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 创建/更新多SKU商品的SKU列表
    /// </summary>
    public class SkuSaveBacthRequest
    {
        /// <summary>
        /// 商品id
        /// </summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品外部id
        /// </summary>
        [JsonProperty("product_out_id")]
        public string ProductOutId { get; set; }

        /// <summary>
        /// SKU列表
        /// </summary>
        [JsonProperty("skus")]
        public List<SkuStruct> Skus { get; set; }

        /// <summary>
        /// 商家ID，须具备授权关系
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }
    }
}
