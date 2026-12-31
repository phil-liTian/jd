using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ThirdProduct.Model
{
    /// <summary>
    /// 校验商品库存
    /// </summary>
    public class CheckProductStockModel
    {
        /// <summary>
        /// 商品sku编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 商品sku数量
        /// </summary>
        public  int SkuNum { get;set; }
    }
}
