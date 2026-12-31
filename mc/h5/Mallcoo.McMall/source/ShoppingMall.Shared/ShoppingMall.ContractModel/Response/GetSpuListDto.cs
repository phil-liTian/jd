using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Response
{
    /// <summary>
    /// 获取商品spu列表
    /// </summary>
    public class GetSpuListDto
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///商品默认sku划线价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 商品默认SKU销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 商品默认SKU需支付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品默认SKU需支付积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 库存数
        /// </summary>
        public long StoreCount { get; set; }
    }
}
