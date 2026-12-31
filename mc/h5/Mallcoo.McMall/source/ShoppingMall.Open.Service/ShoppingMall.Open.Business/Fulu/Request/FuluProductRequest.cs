using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Fulu.Request
{
    /// <summary>
    /// 福禄商品变更通知参数
    /// </summary>
    public class FuluProductRequest
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 商品变更类型：1、商品状态变更，2、商品价格变更
        /// </summary>
        public int changedType { get; set; }

        /// <summary>
        /// 商品变更后的状态：上架，下架
        /// </summary>
        public string productSaleStatus { get; set; }


        /// <summary>
        /// 商品变更后的价格
        /// </summary>
        public string productPrice { get; set; }
    }
}
