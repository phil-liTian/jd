using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取商品 适用商户
    /// </summary>
    public class GetProductSuitShopRequset
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 用户当前位置经度
        /// </summary>
        public double Lng { get; set; }

        /// <summary>
        /// 用户当前位置纬度
        /// </summary>
        public double Lat { get; set; }

    }
}
