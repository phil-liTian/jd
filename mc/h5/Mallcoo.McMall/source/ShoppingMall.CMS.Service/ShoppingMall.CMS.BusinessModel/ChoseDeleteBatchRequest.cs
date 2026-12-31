using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 聚合分类 商品批量删除
    /// </summary>
    public class ChoseDeleteBatchRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 选择商品ID 集合
        /// </summary>
        public List<long> ItemIds { get; set; }
    }
}
