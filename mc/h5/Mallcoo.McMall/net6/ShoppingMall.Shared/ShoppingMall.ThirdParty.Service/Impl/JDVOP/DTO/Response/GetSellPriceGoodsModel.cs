using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class GetSellPriceGoodsModel
    {
        /// <summary>
        /// 京东前台划线价,现在只有图书频道能露出，其他的因政策原因已不允许展示。仅供参考
        /// </summary>
        public string MarketPrice { get; set; }
        /// <summary>
        /// 税额
        /// </summary>
        public string TaxPrice { get; set; }
        /// <summary>
        /// 商品ID
        /// </summary>
        public long SkuId { get; set; }
        /// <summary>
        /// 京东价，仅供参考，当此参数返回null或者返回值小于0时，表示暂无报价，建议客户前台不上架该SKU
        /// </summary>
        public string JdPrice { get; set; }
        /// <summary>
        /// 京东销售价，实际下单价格以此为准，当此参数返回null或者返回值小于0时，表示暂无报价，建议客户前台不上架该SKU
        /// </summary>
        public string SalePrice { get; set; }
        /// <summary>
        /// 未税价，当此参数返回null或者返回值小于0时，表示暂无报价，建议客户前台不上架该SKU
        /// </summary>
        public string NakedPrice { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public string TaxRatePercentage { get; set; }
    }
}
