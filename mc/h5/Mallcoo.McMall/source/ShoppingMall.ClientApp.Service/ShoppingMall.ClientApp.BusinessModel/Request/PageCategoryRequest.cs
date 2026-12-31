using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 获取分类名称接口入参
    /// </summary>
    public class PageCategoryRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        ///分类Id集合
        /// </summary>
        public List<CategoryMv> CategoryIds { get; set; }
    }

    public class CategoryMv
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long CategoryId { get; set; }

        /// <summary>
        /// 分类类型 1 精选分类 2 聚合分类
        /// </summary>
        public CategoryType CategoryType { get; set; }

    }
}
