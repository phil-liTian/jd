using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{
    /// <summary>
    /// 获取商品名称
    /// </summary>
    public class ProductInfoForCQRequest : BaseForVirtualRequest
    {
        /// <summary>
        /// 商品sku编码
        /// </summary>
        public long SkuID { get; set; } 
    }
}
