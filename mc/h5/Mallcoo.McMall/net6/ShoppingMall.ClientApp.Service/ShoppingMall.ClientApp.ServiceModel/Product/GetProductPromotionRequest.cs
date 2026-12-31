using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Product
{
    /// <summary>
    /// 获取商品优惠信息
    /// </summary>
    public class GetProductPromotionRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 版本号 从2.0开始
        /// </summary>
        public int Version { get; set; } = 2;
    }
}
