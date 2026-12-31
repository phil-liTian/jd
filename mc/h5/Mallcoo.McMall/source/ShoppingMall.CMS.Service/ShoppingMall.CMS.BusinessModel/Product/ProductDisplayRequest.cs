using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 公共商品 在 此商场 的 展示/隐藏 操作 入参
    /// </summary>
    public class ProductDisplayRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品IDs
        /// </summary>
        public List<long> ProductIDs { get; set; }

        /// <summary>
        /// 商品 展示 / 隐藏
        /// </summary>
        public bool IsDisplayOn { get; set; }
    }
}
