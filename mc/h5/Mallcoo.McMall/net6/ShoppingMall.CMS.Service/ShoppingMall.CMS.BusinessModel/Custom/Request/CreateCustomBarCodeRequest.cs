using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 生成商品码
    /// </summary>
    public class CreateCustomBarCodeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// sku 编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 当前批次
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 生成数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 序列号区间
        /// </summary>
        public string SerialNbrRange { get; set; }
    }
}
