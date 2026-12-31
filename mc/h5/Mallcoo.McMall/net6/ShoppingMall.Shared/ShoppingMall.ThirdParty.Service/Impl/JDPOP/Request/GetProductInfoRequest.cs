using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request
{
    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class GetProductInfoRequest
    {
        /// <summary>
        /// SKUID
        /// </summary>
        public string skuId { get; set; }
    }
}
