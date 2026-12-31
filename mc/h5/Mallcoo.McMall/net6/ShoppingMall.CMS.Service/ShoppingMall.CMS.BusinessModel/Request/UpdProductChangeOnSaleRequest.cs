using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 更新商户商品上架审核字段
    /// </summary>
    public class UpdProductChangeOnSaleRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否商品上架审核
        /// </summary>
        public  bool IsProductChangeOnSale { get; set; }
    }
}
