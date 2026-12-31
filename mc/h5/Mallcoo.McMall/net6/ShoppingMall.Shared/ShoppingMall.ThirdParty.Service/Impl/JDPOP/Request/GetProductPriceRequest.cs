using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request
{
    /// <summary>
    /// 获取SKU价格
    /// </summary>
    public class GetProductPriceRequest
    {
        /// <summary>
        /// SKUID
        /// </summary>
        public string skuId { get; set; }
    }
}
