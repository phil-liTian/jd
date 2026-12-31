using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 根据指定商品ID集合获取其对应的商品分类对应关系 入参
    /// </summary>
    public class GetCategoryMapListByProductIDsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID集合
        /// </summary>
        public List<long> ProductIDList { get; set; }
    }
}
