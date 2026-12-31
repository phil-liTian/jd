using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response
{
    /// <summary>
    /// 获取SKU价格
    /// </summary>
    public class GetProductPriceDto
    {
        /// <summary>
        /// 商品利润率
        /// </summary>
        [JsonProperty(PropertyName = "profitRate")]
        public decimal ProfitRate { get; set; }

        /// <summary>
        /// sku价格，仅获取价格成功时(isSuccess=true)有值,单位:元 小数点后两位
        /// </summary>

        [JsonProperty(PropertyName = "skuPrice")]
        public decimal SkuPrice { get; set; }

        /// <summary>
        /// 商品价格类型标识(1：基础价格，2：促销价格)
        /// </summary>

        [JsonProperty(PropertyName = "priceTypeMark")]
        public string PriceTypeMark { get; set; }

        /// <summary>
        /// 京东后台价
        /// </summary>

        [JsonProperty(PropertyName = "backStagePrice")]
        public string BackStagePrice { get; set; }

        /// <summary>
        /// 商品skuId
        /// </summary>

        [JsonProperty(PropertyName = "skuId")]
        public string SkuId { get; set; }

        /// <summary>
        /// 是否获取价格成功(若成功，则skuPrice字段返回该sku价格；否则，errorMessage字段返回查询失败原因)
        /// </summary>

        [JsonProperty(PropertyName = "isSuccess")]
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 商品价格更新时间
        /// </summary>

        [JsonProperty(PropertyName = "priceUpdateTime")]
        public long PriceUpdateTime { get; set; }
    }
}
