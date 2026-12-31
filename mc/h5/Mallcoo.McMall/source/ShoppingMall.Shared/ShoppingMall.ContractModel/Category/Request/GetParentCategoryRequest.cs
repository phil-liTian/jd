using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Category.Request
{
    /// <summary>
    /// 获取第一级分类 接口入参
    /// </summary>
    public class GetParentCategoryRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}
