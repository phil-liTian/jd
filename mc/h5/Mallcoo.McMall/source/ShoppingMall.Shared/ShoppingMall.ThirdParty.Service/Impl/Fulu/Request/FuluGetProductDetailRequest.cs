using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class FuluGetProductDetailRequest
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }
    }
}
