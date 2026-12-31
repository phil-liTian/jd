using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{
    /// <summary>
    /// 批量查询基类
    /// </summary>
    public class BaseBatchForCQRequest: BaseForVirtualRequest
    {

        /// <summary>
        /// 商品sku 编码 最大100
        /// </summary>
        public List<long> SkuIdList { get; set; }
    }
}
