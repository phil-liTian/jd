using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.dto
{
    /// <summary>
    /// 定制获取商品sku code
    /// </summary>
    public class GetProductSkuCodeDTO
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// sku 编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string WineRelish { get; set; }

        /// <summary>
        /// sku 状态  1 上架 2 下架  3 删除
        /// </summary>
        public int SkuStatus { get; set; }
    }
}
