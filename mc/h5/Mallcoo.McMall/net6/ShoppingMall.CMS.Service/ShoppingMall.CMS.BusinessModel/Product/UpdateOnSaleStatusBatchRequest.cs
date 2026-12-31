using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class UpdateOnSaleStatusBatchRequest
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
        public BatchOnSaleStatus BatchOnSaleStatus { get; set; }
    }
}
