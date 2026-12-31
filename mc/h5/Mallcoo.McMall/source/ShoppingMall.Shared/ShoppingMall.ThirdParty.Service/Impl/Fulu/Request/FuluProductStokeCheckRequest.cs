using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 商品库存效验
    /// </summary>
    public class FuluProductStokeCheckRequest
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 数量 1-5000
        /// </summary>
        public long buyNum { get; set; }
    }
}
