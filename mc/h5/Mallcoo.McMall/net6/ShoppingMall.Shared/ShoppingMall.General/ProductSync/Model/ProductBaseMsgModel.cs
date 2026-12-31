using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.ProductSync.Model
{
    public class ProductBaseMsgModel
    {
        /// <summary>
        /// 商品sku
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public int Type { get; set; }

        public ProductBaseMsgModel()
        {
        }

        public ProductBaseMsgModel(long skuId, int type)
        {
            SkuId = skuId;
            Type = type;
        }
    }
}
