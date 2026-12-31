using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Category.Request
{
    /// <summary>
    /// 获取第二级分类接口入参
    /// </summary>
    public class GetChildrenCategoryRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 父级分类Id
        /// </summary>
        public long ParentId { get; set; }
    }
}
