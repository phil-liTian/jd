using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 
    /// </summary>
    public class FuluProductStokeCheckModel
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 库存状态：断货、充足
        /// </summary>
        public string stockStatus { get; set; }
    }
}
