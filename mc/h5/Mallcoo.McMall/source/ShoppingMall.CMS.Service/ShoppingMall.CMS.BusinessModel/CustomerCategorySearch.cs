using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CustomerCategorySearch
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public bool? IsParent { get; set; }

        public long ParentID { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public string Name { get; set; }

        /// <summary>
        /// 是否为精选分类
        /// </summary>
        public bool? IsChosen { get; set; }

        /// <summary>
        /// 是否仅展示当前商场的分类（不展示公共商品库分类）
        /// </summary>
        public bool? IsOnlyCurrent { get; set; }

        public string Description { get; set; }

        public string PositionTypeName { get; set; }

        public Mallcoo.Lib.Enum.Status? Status { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public List<SortModel> Sort { get; set; }

        public CustomerCategorySearch()
        {
            this.PageSize = 10;
        }
    }

    /// <summary>
    /// 排序
    /// </summary>
    public class SortModel
    {
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortField { get; set; }

        /// <summary>
        /// 排序类型 asc 正序  desc倒叙
        /// </summary>
        public string SortType { get; set; }
    }
}
