using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XinHe.Request
{
    /// <summary>
    /// 星河 科传商品同步 接口入参
    /// </summary>
    public class XinHeProdutcSyncRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// sku 售价
        /// </summary>
        public decimal SkuSumPrice { get; set; }

        /// <summary>
        /// sku单件成本价
        /// </summary>
        public decimal SkuCostPrice { get; set; }

        /// <summary>
        /// sku库存
        /// </summary>
        public long SkuStoreCount { get; set; }

    }
}
