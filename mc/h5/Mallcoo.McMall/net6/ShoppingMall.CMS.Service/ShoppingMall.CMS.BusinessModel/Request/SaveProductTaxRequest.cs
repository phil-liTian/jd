using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 保存商品税率信息
    /// </summary>
    public class SaveProductTaxRequest
    {

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        public long MallId { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        public decimal Tax { get; set; }

        /// <summary>
        /// 增值税税率
        /// </summary>
        public decimal VATTax { get; set; }

        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string TaxCategoryCode { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string TaxProductCode { get; set; }

        /// <summary>
        /// 是否不开票 true 表示不开票 false 表示开票
        /// </summary>
        public bool BanTax { get; set; }
    }
}
