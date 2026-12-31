using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 获取商品分类名称接口出参
    /// </summary>
    public class PageCategoryBModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long CategoryId { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 分类类型 1 精选分类 2 聚合分类
        /// </summary>
        public CategoryType CategoryType { get; set; }
    }
}
