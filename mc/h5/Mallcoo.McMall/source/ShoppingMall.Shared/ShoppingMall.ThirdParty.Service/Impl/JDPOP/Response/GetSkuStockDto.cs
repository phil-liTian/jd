using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response
{
    /// <summary>
    /// 获取库存状态
    /// </summary>
    public class GetSkuStockDto
    {
        /// <summary>
        /// 库存状态。0：无货 1：有货 2：采购中
        /// </summary>
        [JsonProperty(PropertyName = "areaStockState")]
        public int AreaStockState { get; set; }

        /// <summary>
        /// 采购中商品的预计到货时间
        /// </summary>
        [JsonProperty(PropertyName = "leadTime")]
        public string LeadTime { get; set; }


        [JsonProperty(PropertyName = "skuQuantity")]

        public SkuQuantityInfo SkuQuantity { get;set; }
    }


    public class SkuQuantityInfo
    {
        /// <summary>
        /// 商品数量
        /// </summary>
        [JsonProperty(PropertyName = "skuId")]
        public string skuId { get; set; }

        /// <summary>
        /// 京东商品编号
        /// </summary>
        [JsonProperty(PropertyName = "quantity")]
        public int Quantity { get; set; }
    }
}
