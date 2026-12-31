using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Product
{
    /// <summary>
    /// 获取商品 活动价格接口入参
    /// </summary>
    public class GetActivityPriceRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 获取商品Id 集合
        /// </summary>
        public List<long> ProductIds { get; set; }

        public GetActivityPriceRequest() {
            ProductIds = new List<long>();
        }
    }
}
