using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 批量上下架视图模型
    /// </summary>
    public class UpdateOnSaleStatusBatchModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public List<long> ProductIDs { get; set; }

        /// <summary>
        /// 批量上下架状态
        /// </summary>
        public int BatchOnSaleStatus { get; set; }

    }
}