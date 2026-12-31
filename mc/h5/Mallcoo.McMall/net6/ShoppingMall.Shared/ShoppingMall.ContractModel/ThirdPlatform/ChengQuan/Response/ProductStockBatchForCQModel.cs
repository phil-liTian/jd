using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 批量查询库存状态
    /// </summary>
    public class ProductStockBatchForCQModel
    {
        /// <summary>
        /// 商品sku编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 库存状态  10 有库存 20 无库存
        /// </summary>
        public int StockState { get; set; }
    }
}
